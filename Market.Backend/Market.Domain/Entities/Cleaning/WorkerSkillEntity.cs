using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Service that a worker can perform (many-to-many between workers and services).
/// </summary>
public sealed class WorkerSkillEntity : BaseEntity
{
    public int WorkerId { get; set; }
    public MarketUserEntity Worker { get; set; } = default!;

    public int ServiceId { get; set; }
    public ServiceEntity Service { get; set; } = default!;

    public SkillLevelType Level { get; set; }
}