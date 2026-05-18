using DotisPardazeshNovin.Domain.Common;

namespace DotisPardazeshNovin.Domain.Entities;

public class Comment : BaseEntity
{
    public Guid ProductId { get; set; }

    public Product Product { get; set; }

    public string UserId { get; set; }

    public int Rate { get; set; }

    public string Text { get; set; }

    public bool IsApproved { get; set; }
}