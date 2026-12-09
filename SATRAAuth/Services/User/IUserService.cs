using SATRAAuth.Base;

namespace SATRAAuth.Services.User
{
    public interface IUserService
    {
        Task<PagedResult<UserDtos.UserResultDto>> GetAllAsync(string? Username, /*string? Role,*/ int? pageIndex, int? pageSize, Guid adminId, string adminEmail);
        Task<UserDtos.UserResultDto?> Me(Guid id);
        Task<string> ResetPassword(Guid id, Guid adminId, string adminEmail);
    }
}
