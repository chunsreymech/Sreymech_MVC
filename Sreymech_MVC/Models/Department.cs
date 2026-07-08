using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sreymech_MVC.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<string> StaffMembers { get; set; }

        public Department(int id, string name, List<string> staff)
        {
            Id = id;
            Name = name;
            StaffMembers = staff;
        }
    }
}