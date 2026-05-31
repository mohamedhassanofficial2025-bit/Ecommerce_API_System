using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL
{
    public sealed class ImageUploadDTO
    {
        public IFormFile? File { get; init; }
    }
}
