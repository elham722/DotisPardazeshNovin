using DotisPardazeshNovin.Domain.Common;

namespace DotisPardazeshNovin.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }

    public Order Order { get; set; }

    public decimal Amount { get; set; }

    public string Gateway { get; set; }

    public string RefNumber { get; set; }

    public bool IsSuccess { get; set; }

    public string TrackingCode { get; set; }
}