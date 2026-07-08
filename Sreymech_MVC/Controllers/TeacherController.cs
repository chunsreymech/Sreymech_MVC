using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Sreymech_MVC.Controllers
{
    [Route("Teacher")]
    public class TeacherController : Controller
    {
        public IActionResult TeacherInfo()
        {
            ViewBag.Name = "Soeurng Lim";
            ViewBag.Email = "soeurnglim168@gmail.com";
            ViewBag.Department = "Science and Technology";
            return View();
        }
    }
}