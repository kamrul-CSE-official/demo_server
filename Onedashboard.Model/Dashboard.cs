using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneDashboard.Model
{
    public class DepartmentModel
    {
        public int? Type { get; set; }
        public int? EmpID { get; set; }
        public int? CompanyID { get; set; }
        public int? DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
        public int? HeadOfDepartmentID { get; set; }
        public string? HeadOfDepartment { get; set; }
        public byte[]? HeadOfDepartmentImage { get; set; }
        public int? TotalSection { get; set; }
        public int? TotalEmp { get; set; }
        public SectionModel[]? SectionList { get; set; }
        public EmpModel[]? EmpList { get; set; }
    }

    public class SectionModel : DepartmentModel
    {
        public int? SectionID { get; set; }
        public string? SectionName { get; set; }
        public int? HeadOfSectionID { get; set; }
        public string? HeadOfSection { get; set; }
        public byte[]? HeadOfSectionImage { get; set; }
    }

    public class EmpModel
    {
        public int? EmpID { get; set; }
        public string? EmpName { get; set; }
        public byte[]? EmpImage { get; set; }
        public string? DesignationID { get; set; }
        public string? DesignationName { get; set; }
    }

    public class ItDataModel
    {
        public int? Type { get; set; }
        public int? EmpID { get; set; }
        public string? EMPNO { get; set; }
        public string? EmpName { get; set; }
        public string? Description { get; set; }
        public double? AssignHours { get; set; }
        public double? DurationTime { get; set; }
        public double? RemainingTime { get; set; }
        public int? CurrentAmend { get; set; }

        public string? AmendYear { get; set; }
        public string? AmendMonth { get; set; }
        public string? AmendMonthName { get; set; }
        public int? TotalAmend { get; set; }
        public int? OnTime { get; set; }
        public int? DelayTime { get; set; }

        public int? PresentCount { get; set; }
        public int? HolidayCount { get; set; }
        public int? AbsentCount { get; set; }
        public int? ShortLeaveCount { get; set; }
        public int? LateCount { get; set; }
        public int? LWPCount { get; set; }
        public int? LeaveCount { get; set; }
        public int? TotalAbsentCount { get; set; }

        public double? OverTime { get; set; }
        public double? Covering { get; set; }

        public string? Date { get; set; }
        public int? CompanyID { get; set; }
        public int? DepartmentID { get; set; }
        public int? SectionID { get; set; }
        public string? WorkingMonth { get; set; }
        public double? Score { get; set; }
    }
}
