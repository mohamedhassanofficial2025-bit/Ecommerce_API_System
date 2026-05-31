using EcommerceSystem.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL
{
    public class CartDTO
    {
        /*----------------------------------------------------------------*/
        //Properties
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        /*----------------------------------------------------------------*/
        //Navigation Properties

        public ICollection<CartItemDTO> Items { get; set; }
            = new HashSet<CartItemDTO>();
    }
}
