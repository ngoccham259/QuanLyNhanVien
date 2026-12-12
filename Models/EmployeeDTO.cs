using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyNhanVien.Models
{
    internal class EmployeeDTO
    {
        public string Code { get; set; }
        public string FullName {  get; set; }
        public string PositionName { get; set; }
        public string DepartmentName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
    }
}
