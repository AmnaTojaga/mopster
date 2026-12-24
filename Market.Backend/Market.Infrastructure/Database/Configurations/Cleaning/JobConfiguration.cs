namespace Market.Infrastructure.Database.Configurations.Cleaning;

public sealed class JobConfiguration : IEntityTypeConfiguration<JobEntity>
{
    public void Configure(EntityTypeBuilder<JobEntity> b)
    {
        b.ToTable("Jobs", t => t.HasCheckConstraint("CK_Jobs_Schedule", "[ScheduledEndUtc] > [ScheduledStartUtc]"));

        // One request has at most one job. Soft-deleted rows are ignored.
        b.HasIndex(x => x.RequestId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        b.HasOne(x => x.Request)
            .WithOne(x => x.Job)
            .HasForeignKey<JobEntity>(x => x.RequestId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Worker)
            .WithMany()
            .HasForeignKey(x => x.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}