using DotisPardazeshNovin.Domain.Common;

namespace DotisPardazeshNovin.Domain.Entities;

public class UserAddress : BaseEntity
{
    public string UserId { get; set; }

    public string Province { get; set; }

    public string City { get; set; }

    public string PostalAddress { get; set; }

    public string PostalCode { get; set; }

    public string ReceiverName { get; set; }

    public string ReceiverPhoneNumber { get; set; }
}