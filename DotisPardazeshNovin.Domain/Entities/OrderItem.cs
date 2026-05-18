using DotisPardazeshNovin.Domain.Common;

namespace DotisPardazeshNovin.Domain.Entities;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; set; }

    public Order Order { get; set; }

    public Guid ProductVariantId { get; set; }

    public ProductVariant ProductVariant { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }
}