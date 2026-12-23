using Market.Domain.Common;

namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Rating that a client gives to a completed job, at most one per job.
/// </summary>
public sealed class ReviewEntity : BaseEntity
{
    public int JobId { get; set; }
    public JobEntity Job { get; set; } = default!;

    public int Rating { get; set; }
    public string? Comment { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int MinRating = 1;
        public const int MaxRating = 5;
        public const int CommentMaxLength = 1000;
    }
}