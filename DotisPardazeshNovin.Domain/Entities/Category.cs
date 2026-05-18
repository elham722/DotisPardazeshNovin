using DotisPardazeshNovin.Domain.Common;

namespace DotisPardazeshNovin.Domain.Entities;

public class Category : BaseEntity
{
    public string Title { get; set; }

    public string Slug { get; set; }

    public string Description { get; set; }

    public string ImageUrl { get; set; }

    public Guid? ParentId { get; set; }

    public Category Parent { get; set; }

    public ICollection<Category> Children { get; set; }

    public ICollection<Product> Products { get; set; }
}