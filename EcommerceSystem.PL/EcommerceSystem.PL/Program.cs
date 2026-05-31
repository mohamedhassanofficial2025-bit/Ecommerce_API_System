
using EcommerceSystem.BLL;
using EcommerceSystem.BLL.ServiceExtension;
using EcommerceSystem.DAL;
using EcommerceSystem.DAL.UnitOfWork;
using EcommerceSystem.JWTSetting;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Runtime.CompilerServices;

namespace EcommerceSystem.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            /*----------------------------------------------------------------------*/
            // Add JwtSetting
            builder.Services.Configure<JwtSetting>(builder.Configuration.GetSection("JwtSettings"));

            
            
            /*----------------------------------------------------------------------*/
            builder.Services.AddDbContext<AppDbContext>(optionsAction: options =>
            {
                options.UseSqlServer(connectionString: builder.Configuration.GetConnectionString("EcommerceConnection"));
            }
            );
            /*----------------------------------------------------------------------*/
            
            /*----------------------------------------------------------------------*/
            // Add Identity
            builder.Services.AddIdentity<AppUser, AppRole>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.Configure<IdentityOptions>(options => {
                options.Password.RequiredLength = 4;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
            });
            /*----------------------------------------------------------------------*/
            var jwtSetting = builder.Configuration.GetSection("JwtSettings").Get<JwtSetting>() ?? new JwtSetting();
            //authentication handling
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience= true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSetting.Issuer,
                    ValidAudience = jwtSetting.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(jwtSetting.SecretKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });

            /*----------------------------------------------------------------------*/
            //add policy based authorization
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
                options.AddPolicy("UserOnly", policy => policy.RequireRole("User"));
            });

            /*----------------------------------------------------------------------*/
            // Add Repositories and Managers
            //builder.Services.AddScoped<ICategoryManager, CategoryManager>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ICartRepository, CartRepository>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            // Add CORS policy
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            builder.Services.AddBLLServiceExtension();


            var rootPath = builder.Environment.ContentRootPath;
            var staticFilePath = Path.Combine(rootPath, "Files");
            if (!Directory.Exists(staticFilePath))
            {
                Directory.CreateDirectory(staticFilePath);
            }

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(staticFilePath),
                RequestPath = "/Files"
            });
            app.UseHttpsRedirection();


            app.UseCors("AllowAll");
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
