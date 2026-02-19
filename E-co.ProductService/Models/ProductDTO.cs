namespace E_co.ProductService.Models
{
    public class ProductDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public double Price { get; set; }
        public double DiscountPercentage { get; set; }
        public double Rating { get; set; }
        public int Stock { get; set; }

        public List<string> Tags { get; set; } = new();
        public string Brand { get; set; } = "";
        public string Sku { get; set; } = "";
        public int Weight { get; set; }

        public DimensionsDto Dimensions { get; set; } = new();
        public List<ReviewDto> Reviews { get; set; } = new();

        public string WarrantyInformation { get; set; } = "";
        public string ShippingInformation { get; set; } = "";
        public string AvailabilityStatus { get; set; } = "";
        public string ReturnPolicy { get; set; } = "";
        public int MinimumOrderQuantity { get; set; }

        public MetaDto Meta { get; set; } = new();
        public List<string> Images { get; set; } = new();
        public string Thumbnail { get; set; } = "";
    }

    public class DimensionsDto
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public double Depth { get; set; }
    }

    public class ReviewDto
    {
        public int Rating { get; set; }
        public string Comment { get; set; } = "";
        public string Date { get; set; } = "";
        public string ReviewerName { get; set; } = "";
        public string ReviewerEmail { get; set; } = "";
    }

    public class MetaDto
    {
        public string CreatedAt { get; set; } = "";
        public string UpdatedAt { get; set; } = "";
        public string Barcode { get; set; } = "";
        public string QrCode { get; set; } = "";
    }
}
