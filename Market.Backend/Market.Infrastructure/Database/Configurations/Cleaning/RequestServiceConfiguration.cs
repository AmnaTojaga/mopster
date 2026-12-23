namespace Market.Infrastructure.Database.Configurations.Cleaning;

public sealed class RequestServiceConfiguration : IEntityTypeConfiguration<RequestServiceEntity>
{
    public void Configure(EntityTypeBuilder<RequestServiceEntity> b)
    {
        b.ToTable("RequestServices");

        b.Property(x => x.Note)
            .HasMaxLength(RequestServiceEntity.Constraints.NoteMaxLength);

        // A service can be selected only once per request. Soft-deleted rows are ignored.
        b.HasIndex(x => new { x.RequestId, x.ServiceId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        b.HasOne(x => x.Request)
            .WithMany(x => x.RequestServices)
            .HasForeignKey(x => x.RequestId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Service)
            .WithMany(x => x.RequestServices)
            .HasForeignKey(x => x.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}