using OneDashboard.DAL;
using OneDashboard.Model;

namespace OneDashboard.BLL
{
    public class DashboardBLL
    {
        public readonly DashboardDAL _dashboardDAL;

        public DashboardBLL(DashboardDAL dashboardDAL)
        {
            _dashboardDAL = dashboardDAL;
        }

        public async Task<List<DepartmentModel>?> DepartmentList(DepartmentModel obj)
        {
            return await _dashboardDAL.DepartmentList(obj);
        }

        public async Task<DepartmentModel?> DepartmentEmpList(DepartmentModel obj)
        {
            var departmentList = await _dashboardDAL.DepartmentList(obj);
            if (departmentList != null)
            {
                SectionModel secObj = new SectionModel
                {
                    CompanyID = obj.CompanyID,
                    DepartmentID = obj.DepartmentID
                };
                departmentList[0].EmpList = (await _dashboardDAL.EmpList(secObj))?.ToArray();
                return departmentList[0];
            }
            return null;
        }

        public async Task<List<SectionModel>?> SectionList(SectionModel obj)
        {
            return await _dashboardDAL.SectionList(obj);
        }

        public async Task<SectionModel?> SectionEmpList(SectionModel obj)
        {
            var sectionList = await _dashboardDAL.SectionList(obj);
            if (sectionList != null)
            {
                sectionList[0].EmpList = (await _dashboardDAL.EmpList(obj))?.ToArray();
                return sectionList[0];
            }
            return null;
        }
        
        public async Task<List<ItDataModel>?> ItDataList(ItDataModel obj)
        {
            return await _dashboardDAL.ItDataList(obj);
        }
    }
}
