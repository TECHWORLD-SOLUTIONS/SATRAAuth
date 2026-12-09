# SATRAAuth
Thực hiện chức năng login, Register, phân quyền

- Login, Login lần đầu buộc dùng otp
- Register, có xác thực bằng gmail (otp), 
- Quản lý tài khoản: xem danh sách người dùng và reset password, admin có quyền reset pass (pass random) => user buộc login lai + xác thực gmail 
- Có phân quyền cho User và Admin
- Lịch sử thao tác (web socket): Ghi nhận login, register, reset password và xem danh sách người dùng
- Dùng restful api
