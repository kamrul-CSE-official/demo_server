using OneDashboard.DAL.Data;
using OneDashboard.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneDashboard.DAL
{
    public class WMSDAL
    {
        private readonly Execute _exec;

        public WMSDAL(Execute exec)
        {
            _exec = exec;
        }

        public async Task<List<DeviceTypeModel>?> DeviceTypeList(DeviceTypeModel obj)
        {
            try
            {
                List<DeviceTypeModel>? result = await _exec.QueryAsync<DeviceTypeModel, DeviceTypeModel>("[MachineAutomation].[WMS].[spDeviceType]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the DeviceType stored procedure.", ex);
            }
        }

        public async Task<SaveModel?> DeviceTypeSave(DeviceTypeModel obj)
        {
            try
            {
                SaveModel? result = await _exec.QuerySingleAsync<SaveModel, DeviceTypeModel>("[MachineAutomation].[WMS].[spDeviceType]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the DeviceType stored procedure.", ex);
            }
        }
        
        public async Task<List<DeviceInfoModel>?> DeviceInfoList(DeviceInfoModel obj)
        {
            try
            {
                List<DeviceInfoModel>? result = await _exec.QueryAsync<DeviceInfoModel, DeviceInfoModel>("[MachineAutomation].[WMS].[spDeviceInformation]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the DeviceInformation stored procedure.", ex);
            }
        }
        
        public async Task<SaveModel?> DeviceInfoSave(DeviceInfoModel obj)
        {
            try
            {
                SaveModel? result = await _exec.QuerySingleAsync<SaveModel, DeviceInfoModel>("[MachineAutomation].[WMS].[spDeviceInformation]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the DeviceInformation stored procedure.", ex);
            }
        }
        
        public async Task<List<DeviceValueModel>?> DeviceValueList(DeviceValueModel obj)
        {
            try
            {
                List<DeviceValueModel>? result = await _exec.QueryAsync<DeviceValueModel, DeviceValueModel>("[MachineAutomation].[WMS].[spDeviceInformation]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the DeviceInformation stored procedure.", ex);
            }
        }

        public async Task<SaveModel?> DeviceValueSave(DeviceValueModel obj)
        {
            try
            {
                SaveModel? result = await _exec.QuerySingleAsync<SaveModel, DeviceValueModel>("[MachineAutomation].[WMS].[spDeviceInformation]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the DeviceInformation stored procedure.", ex);
            }
        }

        public async Task<List<DeviceInfoModel>?> WMSDashboard(DeviceInfoModel obj)
        {
            try
            {
                List<DeviceInfoModel>? result = await _exec.QueryAsync<DeviceInfoModel, DeviceInfoModel>("[MachineAutomation].[WMS].[spDashboardValue]", obj, true);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while executing the DeviceInformation stored procedure.", ex);
            }
        }
    }
}
