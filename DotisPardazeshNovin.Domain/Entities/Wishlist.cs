using DotisPardazeshNovin.Domain.Common;

namespace DotisPardazeshNovin.Domain.Entities;

public class Wishlist : BaseEntity
{
    public string UserId { get; set; }

    public Guid ProductId { get; set; }

    public Product Product { get; set; }
}