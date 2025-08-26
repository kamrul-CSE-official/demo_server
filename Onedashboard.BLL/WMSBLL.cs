using Microsoft.AspNetCore.Mvc;
using OneDashboard.DAL;
using OneDashboard.Model;

namespace OneDashboard.BLL
{
    public class WMSBLL : ControllerBase
    {
        public readonly WMSDAL _wmsDAL;

        public WMSBLL(WMSDAL wmsDAL)
        {
            _wmsDAL = wmsDAL;
        }

        public async Task<List<DeviceTypeModel>?> DeviceTypeList(DeviceTypeModel obj)
        {
            obj.Type = 0;
            return await _wmsDAL.DeviceTypeList(obj);
        }

        public async Task<SaveModel?> DeviceTypeSave(DeviceTypeModel obj)
        {
            obj.Type = 1;
            return await _wmsDAL.DeviceTypeSave(obj);
        }
        
        public async Task<List<DeviceInfoModel>?> DeviceInfoList(DeviceInfoModel obj)
        {
            obj.Type = 0;
            return await _wmsDAL.DeviceInfoList(obj);
        }
        
        public async Task<SaveModel?> DeviceInfoSave(DeviceInfoModel obj)
        {
            obj.Type = 1;
            return await _wmsDAL.DeviceInfoSave(obj);
        }
        
        public async Task<List<DeviceValueModel>?> DeviceValueList(DeviceValueModel obj)
        {
            obj.Type = 2;
            return await _wmsDAL.DeviceValueList(obj);
        }

        public async Task<SaveModel?> DeviceValueSave(List<DeviceValueModel> obj)
        {
            SaveModel? result = null;
            foreach (DeviceValueModel item in obj)
            {
                item.Type = 3;
                result = await _wmsDAL.DeviceValueSave(item);
            }
            return result;
        }
        
        public async Task<List<DeviceInfoModel>?> WMSDashboard(DeviceInfoModel obj)
        {
            return await _wmsDAL.WMSDashboard(obj);
        }
    }
}
