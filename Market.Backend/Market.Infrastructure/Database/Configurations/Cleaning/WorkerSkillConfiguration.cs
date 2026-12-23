namespace Market.Infrastructure.Database.Configurations.Cleaning;

public sealed class WorkerSkillConfiguration : IEntityTypeConfiguration<WorkerSkillEntity>
{
    public void Configure(EntityTypeBuilder<WorkerSkillEntity> b)
    {
        b.ToTable("WorkerSkills");

        // A worker has each skill only once. Soft-deleted rows are ignored.
        b.HasIndex(x => new { x.WorkerId, x.ServiceId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        b.HasOne(x => x.Worker)
            .WithMany()
            .HasForeignKey(x => x.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Service)
            .WithMany(x => x.WorkerSkills)
            .HasForeignKey(x => x.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}