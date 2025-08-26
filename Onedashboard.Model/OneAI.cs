using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneDashboard.Model
{

    public class SendMessageModel
    {
        public int? EmpID { get; set; }
        public string? ParentID { get; set; }
        public string? Content { get; set; }
        public int? ID { get; set; }
        public string? CreatedAT { get; set; }
        public string? UpdatedAT { get; set; }
        public int? IsActive { get; set; }
        public int? Status { get; set; }
        public string? Role { get; set; }
        public byte[]? Image { get; set; }
        public string? Dept { get; set; }
        public string? Name { get; set; }
    }

    public class NumberOfActiveUsersModel
    {
        public int? Total { get; set; }
    }
    public class DepartmentModels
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

    public class EmplyeeImageRandomModel
    {
        public string? EmpID { get; set; }
        public byte[]? UserImage { get; set; }
    }

    public class NewMessageModel
    {
        public string? ParentID { get; set; }
        public string? Content { get; set; }
        public string? Prompt { get; set; }
        public string? ResponseText { get; set; }
        public int? EmpID { get; set; }
        public int? IsActive { get; set; }
        public int? Status { get; set; }
        public string? Role { get; set; }
        public int? CompanyID { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
        public int? Type { get; set; }
    }

    public class ContentBlock
    {
        public string role { get; set; } = "user";
        public List<Part> parts { get; set; } = new();
    }

    public class Part
    {
        public string text { get; set; } = string.Empty;
    }

    public class ChatHistoryModel
    {
        public string? CreatedDate { get; set; }
        public string? ParentID { get; set; }
        public string? Title { get; set; }
        public int? EmpID { get; set; }
    }


}
