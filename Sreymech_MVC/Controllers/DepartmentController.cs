using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Sreymech_MVC.Models;

namespace Sreymech_MVC.Controllers
{
    [Route("[controller]")]
    public class DepartmentController : Controller
    {
        //លំហាត់ទី5.5

        public IActionResult DepartmentStaff()
        {
            var department = new Department
            (
                 101,
                "IT Department",
                new List<string>
                {
                    "Sreymech",
                    "Bona",
                    "Minea"
                }
            );
            return View(department);
        }
    }
}