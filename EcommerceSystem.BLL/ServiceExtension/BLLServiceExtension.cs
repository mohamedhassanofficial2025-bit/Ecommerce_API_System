using EcommerceSystem.BLL;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.BLL.ServiceExtension
{
    public static class BLLServiceExtension
    {
        public static void AddBLLServiceExtension(this IServiceCollection Services)
        {
            // Add your service extension logic here
            Services.AddScoped<ICategoryManager, CategoryManager>();
            Services.AddScoped<IProductManager, ProductManager>();
            Services.AddScoped<ICartManager, CartManager>();
            Services.AddScoped<IOrderManager, OrderManager>();
            Services.AddScoped<IImageManager, ImageManager>();
            Services.AddValidatorsFromAssembly(typeof(BLLServiceExtension).Assembly);
            Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
        }
    }
}
