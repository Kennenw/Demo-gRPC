namespace E_co.ProductService.Entities;

public partial class CartItem
{
    public int CartId { get; set; }

    public int VariantId { get; set; }

    public int Quantity { get; set; }

    public string? Alias { get; set; }

    public string? AdditionalData { get; set; }

    public bool? Deleted { get; set; }

    public virtual Cart Cart { get; set; } = null!;

    public virtual ProductVariant Variant { get; set; } = null!;
}
