using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Note about a job.
/// </summary>
public sealed class JobNoteEntity : BaseEntity
{
    public int JobId { get; set; }
    public JobEntity Job { get; set; } = default!;

    public int AuthorUserId { get; set; }
    public MarketUserEntity AuthorUser { get; set; } = default!;

    public string Note { get; set; } = string.Empty;

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int NoteMaxLength = 1000;
    }
}