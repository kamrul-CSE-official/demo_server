using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OneDashboard.Model
{
    public class SaveModel
    {
        public string? Code { get; set; }
        public int? Status { get; set; }
        public string? Message { get; set; }
    }

    public class DeviceTypeModel
    {
        public int? Type { get; set; }
        public int? DeviceTypeId { get; set; }
        public string? DeviceTypeName { get; set; }
        public int? InputTypeId { get; set; }
        public string? InputType { get; set; }
        public int? DeviceTypeStatus { get; set; }
        public int? EnteredBy { get; set; }
        public string? Entered { get; set; }
        public DateTime? EnteredOn { get; set; }
        public int? UpdatedBy { get; set; }
        public string? Updated { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? SortColumn { get; set; }
    }

    public class DeviceInfoModel : CompanyModel
    {
        public int? Type { get; set; }
        public int? DeviceId { get; set; }
        public string? DeviceName { get; set; }
        public int? DeviceTypeId { get; set; }
        public int? InputTypeId { get; set; }
        public string? InputType { get; set; }
        public string? DeviceTypeName { get; set; }
        public string? Location { get; set; }
        public double? Value { get; set; }
        public int? DeviceStatus { get; set; }
        public int? EnteredBy { get; set; }
        public string? Entered { get; set; }
        public DateTime? EnteredOn { get; set; }
        public int? UpdatedBy { get; set; }
        public string? Updated { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? SortColumn { get; set; }

        public decimal? PositionTop { get; set; }
        public decimal? PositionLeft { get; set; }

        public int? Year { get; set; }
        public int? Month { get; set; }
        
    }

    public class DeviceValueModel
    {
        public int? Type { get; set; }
        public int? DeviceId { get; set; }
        public string? DeviceName { get; set; }
        public int? DeviceTypeId { get; set; }
        public string? DeviceTypeName { get; set; }
        public string? InputType { get; set; }
        public string? Location { get; set; }
        public double? Value { get; set; }
        public int? DeviceStatus { get; set; }
    }
}
