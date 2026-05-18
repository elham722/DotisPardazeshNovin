using DotisPardazeshNovin.Domain.Common;

namespace DotisPardazeshNovin.Domain.Entities;

public class Cart : BaseEntity
{
    public string UserId { get; set; }

    public ICollection<CartItem> Items { get; set; }
}