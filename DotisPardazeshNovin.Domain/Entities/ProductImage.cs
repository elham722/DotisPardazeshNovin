using DotisPardazeshNovin.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DotisPardazeshNovin.Domain.Entities
{
    public class ProductImage : BaseEntity
    {
        public string ImageUrl { get; set; }

        public bool IsMain { get; set; }

        public Guid ProductId { get; set; }

        public Product Product { get; set; }
    }
}
