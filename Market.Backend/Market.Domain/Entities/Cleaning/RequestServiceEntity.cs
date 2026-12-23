using Market.Domain.Common;

namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Service selected in a request (many-to-many between requests and services).
/// </summary>
public sealed class RequestServiceEntity : BaseEntity
{
    public int RequestId { get; set; }
    public RequestEntity Request { get; set; } = default!;

    public int ServiceId { get; set; }
    public ServiceEntity Service { get; set; } = default!;

    /// <summary>
    /// Client's note for this service only, e.g. "balcony windows too".
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int NoteMaxLength = 500;
    }
}