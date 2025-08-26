using OneDashboard.DAL.Data;
using OneDashboard.Model;

namespace OneDashboard.DAL
{
    public class AuthDAL
    {
        private readonly Execute _exec;

        public AuthDAL(Execute exec)
        {
            _exec = exec;
        }

        public async Task<LoginResponse?> LoginAsync(UserLoginModel userObj)
        {
            try
            {
                LoginResponse? result = await _exec.QuerySingleAsync<LoginResponse, UserLoginModel>("[ERP].[Auth].[spValidUser]", userObj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the user login.", ex);
            }
        }

        public async Task<UserProfileModel?> Profile(UserProfileModel obj)
        {
            try
            {
                UserProfileModel? result = await _exec.QuerySingleAsync<UserProfileModel, UserProfileModel>("[ERP].[Auth].[spUserProfile]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the user profile.", ex);
            }
        }

        public async Task<KPIModel?> EmpKPI(KPIModel obj)
        {
            try
            {
                KPIModel? result = await _exec.QuerySingleAsync<KPIModel, KPIModel>("[ERP].[KPI].[spGetEmployeesforHierarchicicalTreeRoot]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the user Emp KPI.", ex);
            }
        }

        public async Task<CustomThemeModel?> CustomTheme(CustomThemeModel obj)
        {
            try
            {
                CustomThemeModel? result = await _exec.QuerySingleAsync<CustomThemeModel, CustomThemeModel>("[ERP].[Auth].[spCustomTheme]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the custom theme.", ex);
            }
        }

        public async Task<List<CompanyModel>?> CompanyInfo(CompanyModel obj)
        {
            try
            {
                List<CompanyModel>? result = await _exec.QueryAsync<CompanyModel, CompanyModel>("[MachineAutomation].[SRS].[spgetEmpCompany]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the company info.", ex);
            }
        }
    }
}
