using Market.Domain.Common;

namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Cleaning request sent by a client for one property.
/// </summary>
public sealed class RequestEntity : BaseEntity
{
    public int PropertyId { get; set; }
    public PropertyEntity Property { get; set; } = default!;

    public RequestStatusType Status { get; set; } = RequestStatusType.Pending;

    /// <summary>
    /// Filled in only when the request is rejected.
    /// </summary>
    public string? RejectionReason { get; set; }

    public DateTime PreferredDateUtc { get; set; }
    public string? ClientNote { get; set; }

    public ICollection<RequestServiceEntity> RequestServices { get; private set; } = new List<RequestServiceEntity>();

    /// <summary>
    /// Exists only after the request is approved.
    /// </summary>
    public JobEntity? Job { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int RejectionReasonMaxLength = 500;
        public const int ClientNoteMaxLength = 1000;
    }
}