using System;
using System.Collections.Generic;
using System.Text;

namespace DotisPardazeshNovin.Domain.Entities
{
    public class UserAddress
    {
        public int Id { get; set; }
        public string UserId { get; set; } // به جدول Identity User وصل می‌شود
        public string Province { get; set; } // استان
        public string City { get; set; } // شهر
        public string PostalAddress { get; set; } // آدرس دقیق پستی
        public string PostalCode { get; set; }
        public string ReceiverName { get; set; } // نام تحویل گیرنده
        public string ReceiverPhoneNumber { get; set; }

        // انتیتی کاربر را اینجا متصل می‌کنید
    }
}
