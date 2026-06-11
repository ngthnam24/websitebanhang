using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanHang.Models;

namespace WebsiteBanHang.Controllers.Api
{
    [Route("api/auth")]
    [ApiController]
    public class AuthApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public AuthApiController(ApplicationDbContext context) { _context = context; }

        public class LoginRequest { public string Email { get; set; } = ""; public string Password { get; set; } = ""; public bool GhiNho { get; set; } = true; }
        public class RegisterRequest { public string HoTen { get; set; } = ""; public string Email { get; set; } = ""; public string MatKhau { get; set; } = ""; public string XacNhanMatKhau { get; set; } = ""; }
        public class ApiResponse<T> { public bool ThanhCong { get; set; } public string ThongBao { get; set; } = ""; public T? DuLieu { get; set; } public string? MaLoi { get; set; } }
        public class ThongTinNguoiDung { public int Id { get; set; } public string HoTen { get; set; } = ""; public string Email { get; set; } = ""; public DateTime NgayTao { get; set; } }

        [HttpPost("dang-nhap")]
        public async Task<ActionResult<ApiResponse<ThongTinNguoiDung>>> DangNhap([FromBody] LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Email))
                return BadRequest(new ApiResponse<ThongTinNguoiDung> { ThanhCong = false, ThongBao = "Vui lòng nhập địa chỉ email.", MaLoi = "EMAIL_TRONG" });
            if (string.IsNullOrWhiteSpace(req.Password))
                return BadRequest(new ApiResponse<ThongTinNguoiDung> { ThanhCong = false, ThongBao = "Vui lòng nhập mật khẩu.", MaLoi = "MAT_KHAU_TRONG" });

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.Password))
                return Unauthorized(new ApiResponse<ThongTinNguoiDung> { ThanhCong = false, ThongBao = "Email hoặc mật khẩu không chính xác.", MaLoi = "SAI_THONG_TIN" });

            var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, user.Id.ToString()), new(ClaimTypes.Name, user.FullName), new(ClaimTypes.Email, user.Email) };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = req.GhiNho, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7) });

            return Ok(new ApiResponse<ThongTinNguoiDung> { ThanhCong = true, ThongBao = $"Chào mừng {user.FullName}! Đăng nhập thành công.",
                DuLieu = new ThongTinNguoiDung { Id = user.Id, HoTen = user.FullName, Email = user.Email, NgayTao = user.CreatedAt } });
        }

        [HttpPost("dang-ky")]
        public async Task<ActionResult<ApiResponse<ThongTinNguoiDung>>> DangKy([FromBody] RegisterRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.HoTen))
                return BadRequest(new ApiResponse<ThongTinNguoiDung> { ThanhCong = false, ThongBao = "Vui lòng nhập họ tên.", MaLoi = "HO_TEN_TRONG" });
            if (string.IsNullOrWhiteSpace(req.Email))
                return BadRequest(new ApiResponse<ThongTinNguoiDung> { ThanhCong = false, ThongBao = "Vui lòng nhập email.", MaLoi = "EMAIL_TRONG" });
            if (req.MatKhau.Length < 6)
                return BadRequest(new ApiResponse<ThongTinNguoiDung> { ThanhCong = false, ThongBao = "Mật khẩu phải có ít nhất 6 ký tự.", MaLoi = "MAT_KHAU_NGAN" });
            if (req.MatKhau != req.XacNhanMatKhau)
                return BadRequest(new ApiResponse<ThongTinNguoiDung> { ThanhCong = false, ThongBao = "Mật khẩu xác nhận không khớp.", MaLoi = "XAC_NHAN_KHONG_KHOP" });
            if (await _context.Users.AnyAsync(u => u.Email == req.Email))
                return Conflict(new ApiResponse<ThongTinNguoiDung> { ThanhCong = false, ThongBao = "Email này đã được đăng ký.", MaLoi = "EMAIL_DA_TON_TAI" });

            var user = new User { FullName = req.HoTen, Email = req.Email, Password = BCrypt.Net.BCrypt.HashPassword(req.MatKhau), CreatedAt = DateTime.Now };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<ThongTinNguoiDung> { ThanhCong = true, ThongBao = $"Đăng ký thành công! Chào mừng {user.FullName}!",
                DuLieu = new ThongTinNguoiDung { Id = user.Id, HoTen = user.FullName, Email = user.Email, NgayTao = user.CreatedAt } });
        }

        [HttpPost("dang-xuat")]
        public async Task<ActionResult<ApiResponse<object>>> DangXuat()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(new ApiResponse<object> { ThanhCong = true, ThongBao = "Đăng xuất thành công!" });
        }

        [HttpGet("trang-thai")]
        public ActionResult<ApiResponse<ThongTinNguoiDung>> KiemTraTrangThai()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return Unauthorized(new ApiResponse<ThongTinNguoiDung> { ThanhCong = false, ThongBao = "Bạn chưa đăng nhập.", MaLoi = "CHUA_DANG_NHAP" });
            return Ok(new ApiResponse<ThongTinNguoiDung> { ThanhCong = true, ThongBao = "Đã đăng nhập.",
                DuLieu = new ThongTinNguoiDung { Id = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"), HoTen = User.FindFirst(ClaimTypes.Name)?.Value ?? "", Email = User.FindFirst(ClaimTypes.Email)?.Value ?? "" } });
        }
    }
}
