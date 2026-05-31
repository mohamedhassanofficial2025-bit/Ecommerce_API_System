using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL
{
    public class LoginDTO
    {
        public required string email { get; set; }
        public required string password { get; set; }
    }
}
