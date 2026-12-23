using Market.Application.Abstractions;

namespace Market.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    public DbSet<MarketUserEntity> Users => Set<MarketUserEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<PasswordResetTokenEntity> PasswordResetTokens => Set<PasswordResetTokenEntity>();

    public DbSet<PropertyEntity> Properties => Set<PropertyEntity>();
    public DbSet<ServiceCategoryEntity> ServiceCategories => Set<ServiceCategoryEntity>();
    public DbSet<ServiceEntity> Services => Set<ServiceEntity>();
    public DbSet<RequestEntity> Requests => Set<RequestEntity>();
    public DbSet<RequestServiceEntity> RequestServices => Set<RequestServiceEntity>();
    public DbSet<JobEntity> Jobs => Set<JobEntity>();
    public DbSet<WorkLogEntity> WorkLogs => Set<WorkLogEntity>();
    public DbSet<JobNoteEntity> JobNotes => Set<JobNoteEntity>();
    public DbSet<ReviewEntity> Reviews => Set<ReviewEntity>();
    public DbSet<AbsenceEntity> Absences => Set<AbsenceEntity>();
    public DbSet<NotificationEntity> Notifications => Set<NotificationEntity>();
    public DbSet<WorkerSkillEntity> WorkerSkills => Set<WorkerSkillEntity>();
    public DbSet<AppSettingsEntity> AppSettings => Set<AppSettingsEntity>();

    private readonly TimeProvider _clock;

    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }
}