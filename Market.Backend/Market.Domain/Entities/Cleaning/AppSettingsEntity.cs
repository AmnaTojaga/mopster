using Market.Domain.Common;

namespace Market.Domain.Entities.Cleaning;

/// <summary>
/// Application settings. The table has exactly one row.
/// </summary>
public sealed class AppSettingsEntity : BaseEntity
{
    /// <summary>
    /// Id of the only row.
    /// </summary>
    public const int SingletonId = 1;

    /// <summary>
    /// Start of the working day (local time of the company).
    /// </summary>
    public TimeOnly WorkDayStart { get; set; }

    /// <summary>
    /// End of the working day (local time of the company).
    /// </summary>
    public TimeOnly WorkDayEnd { get; set; }

    /// <summary>
    /// How many hours before the preferred date a request must be sent.
    /// </summary>
    public int MinNoticeHours { get; set; }

    public ThemeType DefaultTheme { get; set; }
}