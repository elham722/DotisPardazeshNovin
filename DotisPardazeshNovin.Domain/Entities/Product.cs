using DotisPardazeshNovin.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DotisPardazeshNovin.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Title { get; set; }

        public string Slug { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public Guid CategoryId { get; set; }

        public Category Category { get; set; }

        public ICollection<ProductImage> Images { get; set; }
    }
}
