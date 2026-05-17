using System;
using System.Collections.Generic;
using System.Text;

namespace DotisPardazeshNovin.Domain.Entities
{
    public class ProductStockProvider
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Color { get; set; } // می‌تواند نال باشد
        public string Warranty { get; set; } // گارانتی
        public decimal Price { get; set; } // قیمت اصلی
        public decimal? DiscountedPrice { get; set; } // قیمت با احتساب تخفیف
        public int Stock { get; set; } // موجودی در انبار

        public Product Product { get; set; }
    }
}
