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

    public IActionResult OrderInvoice()
    {
        Order myOrder = new(168, DateTime.Now, new()
        {
            "iPhone 18 Pro Max",
            "Case iPhone 18 Pro Max",
            "Charger"
        });
        return View(myOrder);
    }

    public IActionResult StudentScoreList()
    {
        List<StudentScore> list = new()
        {
            new(1, "Chun Sreymech", 19,30,39), new(2,"Boy Pirng",10, 29,30)
        };
        return View(list);
    }

    public IActionResult CheckAge(int age = 20)
    {
        ViewBag.Age = age;
        return View();
    }


    public IActionResult CourseList()
    {
        List<string> courses = new()
        {
            "ASP. Net Core MVC",
            "SQL Server DBMS",
            "Flutter Mobile"
        };
        ViewBag.Courses = courses;
        return View();
    }

    //លំហាត់ទី5.6

    public IActionResult DoctorSchedule()
    {
        // Create a list of 2 doctors
        var doctors = new List<Doctor>
        {
            new Doctor
            {
                Id = 1,
                Name = "Dr. Chan Tola",
                Specialty = "Cardiologist",
                AvailableDays = new List<string> { "Monday", "Wednesday", "Friday" }
            },
            new Doctor
            {
                Id = 2,
                Name = "Dr. Keo Neary",
                Specialty = "Pediatrician",
                AvailableDays = new List<string> { "Tuesday", "Thursday" }
            }
        };

        // Pass the list to the View
        return View(doctors);
    }
}
