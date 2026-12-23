namespace Market.Infrastructure.Database.Configurations.Cleaning;

public sealed class AppSettingsConfiguration : IEntityTypeConfiguration<AppSettingsEntity>
{
    public void Configure(EntityTypeBuilder<AppSettingsEntity> b)
    {
        b.ToTable("AppSettings", t => t.HasCheckConstraint("CK_AppSettings_WorkDay", "[WorkDayEnd] > [WorkDayStart]"));
    }
}