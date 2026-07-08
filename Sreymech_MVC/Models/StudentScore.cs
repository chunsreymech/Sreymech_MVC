using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sreymech_MVC.Models
{
    public class StudentScore
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Attendance { get; set; }
        public double Midterm { get; set; }
        public double Final { get; set; }
        public StudentScore(int id, string name, double att, double mid, double final)
        {
            Id = id;
            Name = name;
            Attendance = att;
            Midterm = mid;
            Final = final;
        }

        public double TotalScore() => Attendance + Midterm + Final;
        public string Grade()
        {
            double total = TotalScore();
            if (total >= 90) return "A";
            else if (total >= 80) return "B";
            else if (total >= 70) return "C";
            else if (total >= 60) return "D";
            else if (total >= 50) return "E";
            else return "F";
        }
    }
}