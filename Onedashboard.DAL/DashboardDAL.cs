using OneDashboard.DAL.Data;
using OneDashboard.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneDashboard.DAL
{
    public class DashboardDAL
    {
        private readonly Execute _exec;

        public DashboardDAL(Execute exec)
        {
            _exec = exec;
        }
        
        public async Task<List<DepartmentModel>?> DepartmentList(DepartmentModel obj)
        {
            try
            {
                obj.Type = 1;
                List<DepartmentModel>? result = await _exec.QueryAsync<DepartmentModel, DepartmentModel>("[ERP].[Dashboard].[spDepartment]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the Department Information stored procedure.", ex);
            }
        }

        public async Task<List<SectionModel>?> SectionList(SectionModel obj)
        {
            try
            {
                obj.Type = 2;
                List<SectionModel>? result = await _exec.QueryAsync<SectionModel, SectionModel>("[ERP].[Dashboard].[spDepartment]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the Section Information stored procedure.", ex);
            }
        }

        public async Task<List<EmpModel>?> EmpList(SectionModel obj)
        {
            try
            {
                obj.Type = 3;
                List<EmpModel>? result = await _exec.QueryAsync<EmpModel, SectionModel>("[ERP].[Dashboard].[spDepartment]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the Section Information stored procedure.", ex);
            }
        }

        public async Task<List<ItDataModel>?> ItDataList(ItDataModel obj)
        {
            try
            {
                List<ItDataModel>? result = await _exec.QueryAsync<ItDataModel, ItDataModel>("[ERP].[Dashboard].[spITData]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the Section Information stored procedure.", ex);
            }
        }
        
    }
}
