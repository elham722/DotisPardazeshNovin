using DotisPardazeshNovin.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DotisPardazeshNovin.Domain.Entities
{
    public class OrderItem : BaseEntity
    {
        public Guid ProductId { get; set; }

        public Product Product { get; set; }

        public int Count { get; set; }

        public decimal Price { get; set; }
    }
}
