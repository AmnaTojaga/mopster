using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Property (apartment, office...) that a client wants cleaned.
/// </summary>
public sealed class PropertyEntity : BaseEntity
{
    /// <summary>
    /// Client who owns the property.
    /// </summary>
    public int UserId { get; set; }
    public MarketUserEntity User { get; set; } = default!;

    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public decimal AreaM2 { get; set; }
    public PropertyType Type { get; set; }
    public string? ContactPhone { get; set; }

    public ICollection<RequestEntity> Requests { get; private set; } = new List<RequestEntity>();

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int NameMaxLength = 100;
        public const int AddressMaxLength = 200;
        public const int CityMaxLength = 100;
        public const int ContactPhoneMaxLength = 30;
    }
}