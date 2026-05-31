using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.DAL
{
    public class CartItem
    {
        /*----------------------------------------------------------------*/
        //Properties
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        /*----------------------------------------------------------------*/
        //Navigation Properties
        public int CartId { get; set; }
        public Cart? Cart { get; set; } = null!;
    }
}
