using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication2.Models
{
    public class SaveEmployeeDataModel
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public string Salary { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }
}