using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateDirectory.Models
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public DateTime BirthDate { get; set; }
        public string PositionName { get; set; }
        public string DepartmentName { get; set; }
        public string WorkPhone { get; set; }
        public string MobilePhone { get; set; }
        public string Email { get; set; }
        public string Login { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }

        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
        public string ShortName => $"{LastName} {FirstName?[0]}." + (MiddleName?.Length > 0 ? $"{MiddleName[0]}." : "");
        public int Age => DateTime.Now.Year - BirthDate.Year;
    }
}