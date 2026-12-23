using Market.Domain.Common;

namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Actual start and end of the work on a job. Duration is calculated, not stored.
/// </summary>
public sealed class WorkLogEntity : BaseEntity
{
    public int JobId { get; set; }
    public JobEntity Job { get; set; } = default!;

    public DateTime StartedAtUtc { get; set; }

    /// <summary>
    /// Null while the work is in progress.
    /// </summary>
    public DateTime? EndedAtUtc { get; set; }
}