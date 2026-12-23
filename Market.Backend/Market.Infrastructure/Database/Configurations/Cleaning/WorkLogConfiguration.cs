namespace Market.Infrastructure.Database.Configurations.Cleaning;

public sealed class WorkLogConfiguration : IEntityTypeConfiguration<WorkLogEntity>
{
    public void Configure(EntityTypeBuilder<WorkLogEntity> b)
    {
        b.ToTable("WorkLogs", t => t.HasCheckConstraint("CK_WorkLogs_Period", "[EndedAtUtc] IS NULL OR [EndedAtUtc] >= [StartedAtUtc]"));

        // One job has at most one work log. Soft-deleted rows are ignored.
        b.HasIndex(x => x.JobId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        b.HasOne(x => x.Job)
            .WithOne(x => x.WorkLog)
            .HasForeignKey<WorkLogEntity>(x => x.JobId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}