using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OneDashboard.BLL;
using OneDashboard.Middleware;
using OneDashboard.Model;

namespace OneDashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WMSController : ControllerBase
    {
        private readonly WMSBLL _wmsBLL;

        public WMSController(WMSBLL wmsBLL)
        {
            _wmsBLL = wmsBLL;
        }

        [HttpGet("device-type-list")]
        [Authorize]
        public async Task<IActionResult> DeviceTypeList([FromQuery] DeviceTypeModel? obj)
        {
            if (obj == null)
            {
                obj = new DeviceTypeModel();
            }

            var result = await _wmsBLL.DeviceTypeList(obj);
            return Ok(result);
        }

        [HttpPost("device-type-save")]
        [Authorize]
        public async Task<IActionResult> DeviceTypeSave(DeviceTypeModel obj)
        {
            obj.EnteredBy = int.TryParse(User.FindFirst("EmpID")?.Value, out var empId) ? empId : (int?)null;

            var result = await _wmsBLL.DeviceTypeSave(obj);
            return Ok(result);
        }

        [HttpGet("device-info-list")]
        [Authorize]
        public async Task<IActionResult> DeviceInfoList([FromQuery] DeviceInfoModel? obj)
        {
            if (obj == null)
            {
                obj = new DeviceInfoModel();
            }
            var result = await _wmsBLL.DeviceInfoList(obj);
            return Ok(result);
        }

        [HttpPost("device-info-save")]
        [Authorize]
        public async Task<IActionResult> DeviceInfoSave(DeviceInfoModel obj)
        {
            obj.EnteredBy = int.TryParse(User.FindFirst("EmpID")?.Value, out var empId) ? empId : (int?)null;

            var result = await _wmsBLL.DeviceInfoSave(obj);
            return Ok(result);
        }

        [HttpGet("device-value-list")]
        [ApiKeyAuth]
        public async Task<IActionResult> DeviceValueList([FromQuery] DeviceValueModel? obj)
        {
            if (obj == null)
            {
                obj = new DeviceValueModel();
            }

            var result = await _wmsBLL.DeviceValueList(obj);
            return Ok(result);
        }

        [HttpPost("device-value-save")]
        [ApiKeyAuth]
        public async Task<IActionResult> DeviceValueSave(List<DeviceValueModel> obj)
        {
            var result = await _wmsBLL.DeviceValueSave(obj);
            return Ok(result);
        }

        [HttpGet("wms-dashboard")]
        [Authorize]
        public async Task<IActionResult> WMSDashboard([FromQuery] DeviceInfoModel? obj)
        {
            if (obj == null)
            {
                obj = new DeviceInfoModel();
            }

            var result = await _wmsBLL.WMSDashboard(obj);
            return Ok(result);
        }
    }
}
