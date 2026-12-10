using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SATRAAuth.Base;
using SATRAAuth.Hubs;
using SATRAAuth.Middlewares;
using SATRAAuth.Models;
using SATRAAuth.Services;
using SATRAAuth.Services.Audit;
using SATRAAuth.Services.Auth;
using SATRAAuth.Services.Email;
using SATRAAuth.Services.Otp;
using SATRAAuth.Services.Token;
using SATRAAuth.Services.User;
using System.Security.Claims;
using System.Text;
using static SATRAAuth.Models.JwtSettings;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AuthDB")));

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
var jwtSetting = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();
builder.Services.AddSingleton(jwtSetting);
builder.Services.AddHttpContextAccessor();
// Add services to the container.

builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddControllers();
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = ctx =>
        {
            var message = string.Join("; ", ctx.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Distinct());

            return new BadRequestObjectResult(
                ApiResponse<string?>.ReturnResult(message, null, StatusCodes.Status400BadRequest));
        };
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Satra Auth", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập token theo định dạng: {your token}"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSetting.Issuer,
            ValidAudience = jwtSetting.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSetting.Key))
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async ctx =>
            {
                if (!Guid.TryParse(ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
                    || !int.TryParse(ctx.Principal?.FindFirstValue("ver"), out var ver))
                {
                    ctx.Fail("Token không hợp lệ");
                    return;
                }

                var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var currentVer = await db.Users.AsNoTracking()
                    .Where(u => u.Id == id)
                    .Select(u => (int?)u.TokenVersion)
                    .FirstOrDefaultAsync();

                if (currentVer == null || currentVer != ver)
                    ctx.Fail("Token đã bị thu hồi");
            },

            OnMessageReceived = ctx =>
            {
                var token = ctx.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(token) && ctx.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                    ctx.Token = token;
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddSignalR();
var app = builder.Build();
////////////////////////////////////////////////
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//    db.Database.Migrate();

//    var seeds = app.Configuration.GetSection("SeedUsers").Get<List<SeedUser>>() ?? [];
//    foreach (var s in seeds)
//    {
//        var email = s.Email.Trim().ToLowerInvariant();
//        if (db.Users.Any(u => u.Email == email)) 
//            continue;   

//        db.Users.Add(new SATRAAuth.Models.User
//        {
//            Email = email,
//            PasswordHash = BCrypt.Net.BCrypt.HashPassword(s.Password),
//            Role = s.Role,
//            IsEmailVerified = true,
//            IsFirstLogin = true
//        });
//    }
//    db.SaveChanges();
//}
//////////////////////////////////////////////
app.UseMiddleware<ExceptionMiddleware>();
app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger");
    return Task.CompletedTask;
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication(); 
app.UseAuthorization();
app.MapControllers();
app.MapHub<AuditHub>("/hubs/audit");
app.Run();
