using DotisPardazeshNovin.Domain.Common;

namespace DotisPardazeshNovin.Domain.Entities;

public class ProductImage : BaseEntity
{
    public Guid ProductId { get; set; }

    public Product Product { get; set; }

    public string ImageUrl { get; set; }

    public string Alt { get; set; }

    public bool IsMain { get; set; }

    public int DisplayOrder { get; set; }
}