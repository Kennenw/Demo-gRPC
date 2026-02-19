using System.Text.Json.Serialization;

namespace E_co.ProductService.Models
{
    public class ProductListDTO
    {
        public List<ProductDTO> Products { get; set; } = new();

        public int Total { get; set; }

        public int Skip { get; set; }

        public int Limit { get; set; }
    }
}
