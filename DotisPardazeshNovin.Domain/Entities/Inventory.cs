using DotisPardazeshNovin.Domain.Common;

namespace DotisPardazeshNovin.Domain.Entities;

public class Inventory : BaseEntity
{
    public Guid ProductVariantId { get; set; }

    public ProductVariant ProductVariant { get; set; }

    public int Quantity { get; set; }

    public int ReservedQuantity { get; set; }
}