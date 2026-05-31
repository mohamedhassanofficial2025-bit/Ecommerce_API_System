using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.JWTSetting
{
    public class JwtSetting
    {
        public string Issuer { get; set; }=string.Empty;
        public string Audience { get; set; }=string.Empty;
        public int DurationInMinutes { get; set; } = 60;
        public string SecretKey { get; set; }=string.Empty;

    }
}
