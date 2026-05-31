using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL
{
    public class TokenDTO
    {
        public string Token { get; set; }
        public int Duration { get; set; }
        public string TokenType { get; set; } = "Bearer";

    }
}
