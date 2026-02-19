using Grpc.Core;
using E_co.ProductService.Models;

namespace E_co.ProductService.Services
{ 
    public class ProducterService : Producter.ProducterBase
    {
        private readonly ILogger<ProducterService> _logger;
        private readonly HttpClient _httpClient;
        string baseUrl = "https://dummyjson.com/products";
        public ProducterService(ILogger<ProducterService> logger, HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
        }

        public override async Task<ProductResponse> GetProduct(GetProductRequest request,
                                                                ServerCallContext context)
        {
            var response =
                await _httpClient.GetFromJsonAsync<ProductListDTO>(baseUrl);

            var grpcResponse = new ProductResponse();

            foreach (var p in response!.Products)
            {
                grpcResponse.Products.Add(new ProductDTO
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Category = p.Category,
                    Price = p.Price,
                    DiscountPercentage = p.DiscountPercentage,
                    Rating = p.Rating,
                    Stock = p.Stock,
                    Brand = p.Brand,
                    Sku = p.Sku,
                    Weight = p.Weight,
                    WarrantyInformation = p.WarrantyInformation,
                    ShippingInformation = p.ShippingInformation,
                    AvailabilityStatus = p.AvailabilityStatus,
                    ReturnPolicy = p.ReturnPolicy,
                    MinimumOrderQuantity = p.MinimumOrderQuantity,
                    Thumbnail = p.Thumbnail,

                    Dimensions = p.Dimensions == null ? null : new Dimensions
                    {
                        Width = p.Dimensions.Width,
                        Height = p.Dimensions.Height,
                        Depth = p.Dimensions.Depth
                    },

                    Meta = p.Meta == null ? null : new Meta
                    {
                        CreatedAt = p.Meta.CreatedAt,
                        UpdatedAt = p.Meta.UpdatedAt,
                        Barcode = p.Meta.Barcode,
                        QrCode = p.Meta.QrCode
                    }
                });
            }

            return grpcResponse;
        }

    }
}
