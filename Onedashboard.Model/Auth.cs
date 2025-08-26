using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace OneDashboard.Model
{
    public class UserLoginModel
    {
        public int? UserID { get; set; }
        public string? EmpID { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
    }

    public class LoginResponse : UserLoginModel
    {
        public string? Token { get; set; }
    }

    public class UserProfileModel : SectionModel
    {
        public string? EmpNo { get; set; }
        public string? UserName { get; set; }
        public string? DesignationID { get; set; }
        public string? DesignationName { get; set; }
        public string? LevelName { get; set; }
        public string? JoiningDate { get; set; }
        public string? EndDate { get; set; }
        public string? BirthDate { get; set; }
        public string? ConfirmationDate { get; set; }
        public string? DepartmentOfHead { get; set; }
        public string? SectionOfHead { get; set; }
        public string? OfficialEmailAddress { get; set; }
        public int? NumberOfDepartmentEmployees { get; set; }
        public int? NumberOfSectionEmployees { get; set; }
        public int? KPIRating { get; set; }
        public byte[]? UserImage { get; set; }
        public string? Active { get; set; }

        public List<CompanyModel>? CompanyInfo { get; set; }
        public CustomThemeModel? CustomTheme { get; set; }
    }

    public class CustomThemeModel
    {
        public int? Type { get; set; }
        public int? ThemeId { get; set; }
        public int? EmpID { get; set; }
        public string? ThemeName  { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class KPIModel
    {
        public int? EnteredBy { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public string? Title { get; set; }
    }

    public class CompanyModel
    {
        public int? EmpID { get; set; }

        public int? CompanyID { get; set; }
        public string? CompanyCode { get; set; }
        public string? CompanyName { get; set; }
        public string? TaxRegNo { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? FaxNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? BinNo { get; set; }
    }
}
