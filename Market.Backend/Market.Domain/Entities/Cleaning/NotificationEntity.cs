using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Message shown to one user inside the application.
/// </summary>
public sealed class NotificationEntity : BaseEntity
{
    public int UserId { get; set; }
    public MarketUserEntity User { get; set; } = default!;

    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int MessageMaxLength = 500;
    }
}