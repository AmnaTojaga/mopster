namespace Market.Infrastructure.Database.Configurations.Cleaning;

public sealed class ServiceCategoryConfiguration : IEntityTypeConfiguration<ServiceCategoryEntity>
{
    public void Configure(EntityTypeBuilder<ServiceCategoryEntity> b)
    {
        b.ToTable("ServiceCategories");

        b.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(ServiceCategoryEntity.Constraints.NameMaxLength);

        b.Property(x => x.Description)
            .HasMaxLength(ServiceCategoryEntity.Constraints.DescriptionMaxLength);

        // Category names are unique. Soft-deleted rows are ignored.
        b.HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}