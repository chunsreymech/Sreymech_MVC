using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sreymech_MVC.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public List<string> Items { get; set; }

        public Order(int id, DateTime date, List<string> itmes)
        {
            OrderId = id;
            OrderDate = date;
            Items = itmes;
        }
    }
}