using DotisPardazeshNovin.Domain.Common;
using DotisPardazeshNovin.Domain.Enums;

namespace DotisPardazeshNovin.Domain.Entities;

public class Order : BaseEntity
{
    public string UserId { get; set; }

    public decimal TotalPrice { get; set; }

    public decimal ShippingPrice { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal FinalPrice { get; set; }

    public OrderStatus Status { get; set; }

    public Guid AddressId { get; set; }

    public UserAddress Address { get; set; }

    public ICollection<OrderItem> Items { get; set; }

    public Payment Payment { get; set; }
}