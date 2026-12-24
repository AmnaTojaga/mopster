namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Static (reference) data that every environment needs, including production.
/// It is written into the migration with <c>HasData</c>, so it needs fixed Ids and fixed dates
/// (a value such as <c>DateTime.UtcNow</c> would change the model and create a new migration every time).
/// Demo data for development belongs in <see cref="DynamicDataSeeder"/>.
/// </summary>
public static class StaticDataSeeder
{
    private static readonly DateTime SeedDateUtc = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void Seed(ModelBuilder modelBuilder)
    {
        // The application has exactly one row of settings; the administrator edits it on the Settings screen.
        modelBuilder.Entity<AppSettingsEntity>().HasData(
            new AppSettingsEntity
            {
                Id = AppSettingsEntity.SingletonId,
                WorkDayStart = new TimeOnly(8, 0),
                WorkDayEnd = new TimeOnly(16, 0),
                MinNoticeHours = 24,
                DefaultTheme = ThemeType.Light,
                CreatedAtUtc = SeedDateUtc
            });
    }
}