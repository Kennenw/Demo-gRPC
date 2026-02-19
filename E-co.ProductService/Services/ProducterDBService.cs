using AutoMapper;
using E_co.ProductService.Entities;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;

namespace E_co.ProductService.Services
{ 
    public class ProducterDBService : ProducterDB.ProducterDBBase
    {
        private readonly ILogger<ProducterDBService> _logger;
        private readonly IMapper _mapper;
        private readonly CybersoftMarketplaceDbContext _context;
        public ProducterDBService(ILogger<ProducterDBService> logger, CybersoftMarketplaceDbContext context, IMapper mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _context = context;
        }

        public override async Task<ProductDBResponse> GetProductDB(GetProductDBRequest request, ServerCallContext context)
        {
            var products = await _context.Products
                                    .AsNoTracking()
                                    .Include(p => p.ProductImages)
                                    .Include(p => p.ProductVariants)
                                    .Include(p => p.Ratings)
                                    .Include(p => p.Shop)
                                    .Take(100)
                                    .ToListAsync();
            if (products == null)
                return null!;

            var response = new ProductDBResponse();
            response.Products.AddRange(
                _mapper.Map<List<ProductDBDTO>>(products)
            );

            return response;
        }
    }
}
