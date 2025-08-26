using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OneDashboard.BLL;
using OneDashboard.Model;

namespace OneDashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardBLL _dashboardBLL;

        public DashboardController(DashboardBLL dashboardBLL)
        {
            _dashboardBLL = dashboardBLL;
        }

        [HttpGet("department-list")]
        public async Task<IActionResult> DepartmentList([FromQuery] DepartmentModel? obj)
        {
            if (obj == null)
            {
                obj = new DepartmentModel();
            }
            obj.EmpID = int.TryParse(User.FindFirst("EmpID")?.Value, out var empId) ? empId : (int?)null;
            var result = await _dashboardBLL.DepartmentList(obj);
            return Ok(result);
        }

        [HttpGet("department-emp-list")]
        public async Task<IActionResult> DepartmentEmpList([FromQuery] DepartmentModel? obj)
        {
            if (obj == null)
            {
                obj = new DepartmentModel();
            }
            obj.EmpID = int.TryParse(User.FindFirst("EmpID")?.Value, out var empId) ? empId : (int?)null;
            var result = await _dashboardBLL.DepartmentEmpList(obj);
            return Ok(result);
        }
        
        [HttpGet("section-list")]
        public async Task<IActionResult> SectionList([FromQuery] SectionModel? obj)
        {
            if (obj == null)
            {
                obj = new SectionModel();
            }
            obj.EmpID = int.TryParse(User.FindFirst("EmpID")?.Value, out var empId) ? empId : (int?)null;
            var result = await _dashboardBLL.SectionList(obj);
            return Ok(result);
        }

        [HttpGet("section-emp-list")]
        public async Task<IActionResult> SectionEmpList([FromQuery] SectionModel? obj)
        {
            if (obj == null)
            {
                obj = new SectionModel();
            }
            obj.EmpID = int.TryParse(User.FindFirst("EmpID")?.Value, out var empId) ? empId : (int?)null;
            var result = await _dashboardBLL.SectionEmpList(obj);
            return Ok(result);
        }

        [HttpGet("it-data-list")]
        public async Task<IActionResult> ItDataList([FromQuery] ItDataModel? obj)
        {
            if (obj == null)
            {
                obj = new ItDataModel();
            }
            var result = await _dashboardBLL.ItDataList(obj);
            return Ok(result);
        }
    }
}
