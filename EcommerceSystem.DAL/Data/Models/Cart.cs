using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.DAL
{
    public class Cart
    {
        /*----------------------------------------------------------------*/
        //Properties
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        /*----------------------------------------------------------------*/
        //Navigation Properties

        public ICollection<CartItem>? Items { get; set; }
            = new HashSet<CartItem>();
    }
}
