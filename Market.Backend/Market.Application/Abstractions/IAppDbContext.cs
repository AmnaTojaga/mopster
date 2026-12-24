namespace Market.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    DbSet<MarketUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<PasswordResetTokenEntity> PasswordResetTokens { get; }

    DbSet<PropertyEntity> Properties { get; }
    DbSet<ServiceCategoryEntity> ServiceCategories { get; }
    DbSet<ServiceEntity> Services { get; }
    DbSet<RequestEntity> Requests { get; }
    DbSet<RequestServiceEntity> RequestServices { get; }
    DbSet<JobEntity> Jobs { get; }
    DbSet<WorkLogEntity> WorkLogs { get; }
    DbSet<JobNoteEntity> JobNotes { get; }
    DbSet<ReviewEntity> Reviews { get; }
    DbSet<AbsenceEntity> Absences { get; }
    DbSet<NotificationEntity> Notifications { get; }
    DbSet<WorkerSkillEntity> WorkerSkills { get; }
    DbSet<AppSettingsEntity> AppSettings { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}