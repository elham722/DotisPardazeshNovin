using DotisPardazeshNovin.Domain.Common;

namespace DotisPardazeshNovin.Domain.Entities;

public class ProductVariant : BaseEntity
{
    public Guid ProductId { get; set; }

    public Product Product { get; set; }

    public string SKU { get; set; }

    public string Color { get; set; }

    public string Warranty { get; set; }

    public decimal Price { get; set; }

    public decimal? DiscountedPrice { get; set; }

    public int StockQuantity { get; set; }

    public double Weight { get; set; }

    public bool IsDefault { get; set; }
    public Inventory Inventory { get; set; }
}