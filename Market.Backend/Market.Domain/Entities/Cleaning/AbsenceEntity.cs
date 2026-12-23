using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Period in which a worker is not available.
/// </summary>
public sealed class AbsenceEntity : BaseEntity
{
    public int WorkerId { get; set; }
    public MarketUserEntity Worker { get; set; } = default!;

    public DateOnly DateFrom { get; set; }

    /// <summary>
    /// Last day of the absence (inclusive).
    /// </summary>
    public DateOnly DateTo { get; set; }

    public string? Reason { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int ReasonMaxLength = 500;
    }
}