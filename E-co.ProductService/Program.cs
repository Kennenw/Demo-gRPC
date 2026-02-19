using E_co.ProductService.Entities;
using E_co.ProductService.Mappings;
using E_co.ProductService.Services;
using Microsoft.EntityFrameworkCore;

namespace E_co.ProductService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddGrpc();
            builder.Services.AddHttpClient();

            builder.Services.AddDbContext<CybersoftMarketplaceDbContext>(context => context.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddAutoMapper(typeof(MappingProfile));
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.MapGrpcService<GreeterService>();
            app.MapGrpcService<ProducterService>();
            app.MapGrpcService<ProducterDBService>();
            app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client.");
            
            app.Run();
        }
    }
}