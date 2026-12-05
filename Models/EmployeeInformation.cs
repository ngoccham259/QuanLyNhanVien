using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyNhanVien.Models
{
    internal class EmployeeInformation
    {
        public string FullName { set; get; }
        public string Code { set; get; }
        public string Title {  set; get; }
        public string Status { set; get; }
        public string Department {  set; get; }
        public string PhoneNumber { set; get; }

        public string DateOfBirth { set; get; }

        public string gender { set; get; }
        public string Email { set; get; }
        public DateTime HireDate { set; get; }
        public DateTime EndDate { set; get; }

        public string ContractType { set; get; }
    }                                        
}                                            
