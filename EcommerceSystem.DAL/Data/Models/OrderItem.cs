using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.DAL
{
    public class OrderItem
    {
        /*----------------------------------------------------------------*/
        //Properties
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        /*----------------------------------------------------------------*/
        //Navigation Properties
        public int OrderId { get; set; }
        public Order? Order { get; set; } = null!;
    }
}
