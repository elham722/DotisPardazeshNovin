using DotisPardazeshNovin.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DotisPardazeshNovin.Domain.Entities
{
    public class Order : BaseEntity
    {
        public Guid UserId { get; set; }

        public decimal TotalPrice { get; set; }

        public OrderStatus Status { get; set; }

        public ICollection<OrderItem> Items { get; set; }
    }
}
