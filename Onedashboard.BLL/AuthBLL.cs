using OneDashboard.DAL;
using OneDashboard.Model;

namespace OneDashboard.BLL
{
    public class AuthBLL
    {
        public readonly AuthDAL _authDAL;
        private readonly JwtService _jwtService;

        public AuthBLL(JwtService jwtService, AuthDAL authDAL)
        {
            _jwtService = jwtService;
            _authDAL = authDAL;
        }

        public async Task<LoginResponse?> LoginAsync(UserLoginModel userObj)
        {
            try
            {
                if (string.IsNullOrEmpty(userObj.UserName) || string.IsNullOrEmpty(userObj.Password))
                {
                    return null;
                }

                LoginResponse? result = await _authDAL.LoginAsync(userObj);
                if (result == null)
                {
                    return null;
                }

                if (string.IsNullOrEmpty(result.Password))
                {
                    return null;
                }

                if (userObj.Password != result.Password)
                {
                    return null;
                }

                var token = _jwtService.GenerateToken(result);
                return new LoginResponse { UserID = result.UserID, EmpID = result.EmpID, Token = token };
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while Auth bll processing the user login.", ex);
            }
        }

        public async Task<UserProfileModel?> Profile(UserProfileModel obj)
        {
            try
            {
                UserProfileModel? result = await _authDAL.Profile(obj);
                if (result != null)
                {
                    KPIModel? kpiValue = await _authDAL.EmpKPI(new KPIModel { EnteredBy = result.EmpID, FromDate = result.EndDate, ToDate = result.EndDate });
                    if (kpiValue != null && int.TryParse(kpiValue.Title, out int parsedKpiRating))
                    {
                        result.KPIRating = parsedKpiRating;
                    }

                    result.CompanyInfo = await _authDAL.CompanyInfo(new CompanyModel { EmpID = result.EmpID });
                    result.CustomTheme = await _authDAL.CustomTheme(new CustomThemeModel { EmpID = result.EmpID });
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while Auth bll processing the profile.", ex);
            }
        }
        
        public async Task<CustomThemeModel?> CustomTheme(CustomThemeModel obj)
        {
            try
            {
                CustomThemeModel? result = await _authDAL.CustomTheme(obj);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while Auth bll processing the custom theme.", ex);
            }
        }

        public async Task<List<CompanyModel>?> CompanyInfo(CompanyModel obj)
        {
            try
            {
                List<CompanyModel>? result = await _authDAL.CompanyInfo(obj);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while Auth bll processing the Company Information.", ex);
            }
        }
    }
}
