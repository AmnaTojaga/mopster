using Market.Domain.Common;

namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Cleaning service that a client can request.
/// </summary>
public sealed class ServiceEntity : BaseEntity
{
    public int CategoryId { get; set; }
    public ServiceCategoryEntity Category { get; set; } = default!;

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>
    /// An inactive service stays in old requests but cannot be chosen in new ones.
    /// </summary>
    public bool IsActive { get; set; } = true;

    public ICollection<RequestServiceEntity> RequestServices { get; private set; } = new List<RequestServiceEntity>();
    public ICollection<WorkerSkillEntity> WorkerSkills { get; private set; } = new List<WorkerSkillEntity>();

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