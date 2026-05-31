using EcommerceSystem.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL
{
    public class OrderDTO
    {
        /*----------------------------------------------------------------*/
        //Properties
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;
        /*----------------------------------------------------------------*/
        //Navigation Properties
        public ICollection<OrderItemDTO>? Items { get; set; }
            = new List<OrderItemDTO>();
    }
}
