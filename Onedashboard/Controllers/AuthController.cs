using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OneDashboard.BLL;
using OneDashboard.Model;

namespace OneDashboard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthBLL _authBLL;

        public AuthController(AuthBLL authBLL)
        {
            _authBLL = authBLL;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginModel userObj)
        {
            LoginResponse? result = await _authBLL.LoginAsync(userObj);
            if (result == null || string.IsNullOrEmpty(result.Token))
            {
                return Unauthorized(new { Message = "User credentials are invalid." });
            }

            Response.Cookies.Append("AuthToken", result.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddHours(1)
            });

            return Ok(result);
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> Profile([FromQuery] UserProfileModel? obj)
        {
            if (obj == null)
            {
                obj = new UserProfileModel();
            }

            if (obj.EmpID == null || obj.EmpID == 0)
            {
                obj.EmpID = int.TryParse(User.FindFirst("EmpID")?.Value, out var empId) ? empId : (int?)null;
            }

            UserProfileModel? result = await _authBLL.Profile(obj);
            if (result == null)
            {
                return NotFound(new { Message = "Profile not found." });
            }
            return Ok(result);
        }

        [HttpPost("custom-theme")]
        [Authorize]
        public async Task<IActionResult> CustomTheme(CustomThemeModel? obj)
        {
            if (obj == null)
            {
                obj = new CustomThemeModel();
            }

            if (obj.EmpID == null || obj.EmpID == 0)
            {
                obj.EmpID = int.TryParse(User.FindFirst("EmpID")?.Value, out var empId) ? empId : (int?)null;
            }

            CustomThemeModel? result = await _authBLL.CustomTheme(obj);
            if (result == null)
            {
                return NotFound(new { Message = "Theme not found." });
            }
            return Ok(result);
        }

        [HttpGet("company-info")]
        [Authorize]
        public async Task<IActionResult> CompanyInfo([FromQuery] CompanyModel? obj)
        {
            if (obj == null)
            {
                obj = new CompanyModel();
            }

            if (obj.EmpID == null || obj.EmpID == 0)
            {
                obj.EmpID = int.TryParse(User.FindFirst("EmpID")?.Value, out var empId) ? empId : (int?)null;
            }

            List<CompanyModel>? result = await _authBLL.CompanyInfo(obj);
            if (result == null)
            {
                return NotFound(new { Message = "Company info not found." });
            }
            return Ok(result);
        }
    }

}
