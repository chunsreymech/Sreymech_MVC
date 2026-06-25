using System.Diagnostics;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Sreymech_MVC.Models;

namespace Sreymech_MVC.Controllers;

public class HomeController : Controller
{
    public IActionResult ProductList()
    {
        List<string> products = new()
        {
            "iPhone 15 Pro Max",
            "MacBook Air M3",
            "Apple Watch Series 9",
            "AirPods Pro 2"
        };
        ViewBag.Products = products;
        return View();
    }

    public IActionResult ContactInfo()
    {
        ViewBag.Email = "chunsreymech92@gmail.com";
        ViewBag.Phone = "078 643 052";
        ViewBag.Telegram = "@chunsreymech168";
        return View();
    }


    public IActionResult CheckGrade(double score = 80)
    {
        ViewBag.Score = score;
        return View();
    }
    public IActionResult ServiceList()
    {
        List<string> services = new() {
            "Receiptionist",
            "Service",
            "Waiters",
            "Waitress",
            "Dishwaher"
        };
        ViewBag.Services = services;
        return View();
    }


    public IActionResult EmployeeDetails()
    {
        Emplyees emp = new(1, "Chun Sreymech", 1500m);
        return View(emp);
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
