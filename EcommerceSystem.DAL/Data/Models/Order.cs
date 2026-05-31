using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.DAL
{
    public class Order
    {
        /*----------------------------------------------------------------*/
        //Properties
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Pending"; // 0: Pending, 1: Completed, 2: Cancelled
        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;
        /*----------------------------------------------------------------*/
        //Navigation Properties
        public ICollection<OrderItem>? Items { get; set; }
            = new List<OrderItem>();
    }
}
