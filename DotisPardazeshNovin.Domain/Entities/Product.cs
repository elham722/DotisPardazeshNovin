using DotisPardazeshNovin.Domain.Common;

namespace DotisPardazeshNovin.Domain.Entities;

public class Product : BaseEntity
{
    public string Title { get; set; }

    public string Slug { get; set; }

    public string ShortDescription { get; set; }

    public string Description { get; set; }

    public bool IsPublished { get; set; }

    public Guid BrandId { get; set; }

    public Brand Brand { get; set; }

    public Guid CategoryId { get; set; }

    public Category Category { get; set; }

    public ICollection<ProductImage> Images { get; set; }

    public ICollection<ProductVariant> Variants { get; set; }

    public ICollection<Comment> Comments { get; set; }

    public ICollection<Wishlist> Wishlists { get; set; }
}