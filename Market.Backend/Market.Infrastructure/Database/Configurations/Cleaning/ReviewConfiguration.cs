namespace Market.Infrastructure.Database.Configurations.Cleaning;

public sealed class ReviewConfiguration : IEntityTypeConfiguration<ReviewEntity>
{
    public void Configure(EntityTypeBuilder<ReviewEntity> b)
    {
        b.ToTable("Reviews", t => t.HasCheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5"));

        b.Property(x => x.Comment)
            .HasMaxLength(ReviewEntity.Constraints.CommentMaxLength);

        // One job has at most one review. Soft-deleted rows are ignored.
        b.HasIndex(x => x.JobId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        b.HasOne(x => x.Job)
            .WithOne(x => x.Review)
            .HasForeignKey<ReviewEntity>(x => x.JobId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}