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
    public class ProductController : Controller
    {
        public IActionResult ProductDetails()
        {
            Product prod = new(101, "iPhone 18 Pro Max", 1869.00m);
            return View(prod);
        }
    }
}