namespace Market.Infrastructure.Database.Configurations.Cleaning;

public sealed class RequestConfiguration : IEntityTypeConfiguration<RequestEntity>
{
    public void Configure(EntityTypeBuilder<RequestEntity> b)
    {
        b.ToTable("Requests");

        b.Property(x => x.RejectionReason)
            .HasMaxLength(RequestEntity.Constraints.RejectionReasonMaxLength);

        b.Property(x => x.ClientNote)
            .HasMaxLength(RequestEntity.Constraints.ClientNoteMaxLength);

        // The admin list is filtered by status and date.
        b.HasIndex(x => new { x.Status, x.PreferredDateUtc });

        b.HasOne(x => x.Property)
            .WithMany(x => x.Requests)
            .HasForeignKey(x => x.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}