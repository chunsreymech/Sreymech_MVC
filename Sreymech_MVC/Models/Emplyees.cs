using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sreymech_MVC.Models
{
    public class Emplyees
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public Emplyees(int id, string name, decimal salary)
        {
            ID = id;
            Name = name;
            Salary = salary;
        }
    }
}