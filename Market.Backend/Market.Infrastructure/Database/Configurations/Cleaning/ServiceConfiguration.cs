namespace Market.Infrastructure.Database.Configurations.Cleaning;

public sealed class ServiceConfiguration : IEntityTypeConfiguration<ServiceEntity>
{
    public void Configure(EntityTypeBuilder<ServiceEntity> b)
    {
        b.ToTable("Services");

        b.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(ServiceEntity.Constraints.NameMaxLength);

        b.Property(x => x.Description)
            .HasMaxLength(ServiceEntity.Constraints.DescriptionMaxLength);

        b.HasOne(x => x.Category)
            .WithMany(x => x.Services)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}