using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Domain.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public string ContactNumber { get; set; }

        public int RoomNumber { get; set; }

        public string RoomType { get; set; }
    }
}