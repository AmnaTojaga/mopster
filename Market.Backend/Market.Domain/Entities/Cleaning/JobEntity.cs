using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Job created from an approved request and assigned to one worker.
/// </summary>
public sealed class JobEntity : BaseEntity
{
    public int RequestId { get; set; }
    public RequestEntity Request { get; set; } = default!;

    public int WorkerId { get; set; }
    public MarketUserEntity Worker { get; set; } = default!;

    public DateTime ScheduledStartUtc { get; set; }
    public DateTime ScheduledEndUtc { get; set; }
    public JobStatusType Status { get; set; } = JobStatusType.Assigned;

    /// <summary>
    /// Exists only after the worker clicks "start".
    /// </summary>
    public WorkLogEntity? WorkLog { get; set; }

    /// <summary>
    /// Exists only after the client reviews the completed job.
    /// </summary>
    public ReviewEntity? Review { get; set; }

    public ICollection<JobNoteEntity> Notes { get; private set; } = new List<JobNoteEntity>();
}