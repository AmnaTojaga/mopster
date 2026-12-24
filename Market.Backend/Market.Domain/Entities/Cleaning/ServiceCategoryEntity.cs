using Market.Domain.Common;

namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Group of services, e.g. "Regular cleaning".
/// </summary>
public sealed class ServiceCategoryEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<ServiceEntity> Services { get; private set; } = new List<ServiceEntity>();

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int NameMaxLength = 100;
        public const int DescriptionMaxLength = 500;
    }
}