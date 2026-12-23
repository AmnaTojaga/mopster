namespace Market.Infrastructure.Database.Configurations.Cleaning;

public sealed class PropertyConfiguration : IEntityTypeConfiguration<PropertyEntity>
{
    public void Configure(EntityTypeBuilder<PropertyEntity> b)
    {
        b.ToTable("Properties", t => t.HasCheckConstraint("CK_Properties_AreaM2", "[AreaM2] > 0"));

        b.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(PropertyEntity.Constraints.NameMaxLength);

        b.Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(PropertyEntity.Constraints.AddressMaxLength);

        b.Property(x => x.City)
            .IsRequired()
            .HasMaxLength(PropertyEntity.Constraints.CityMaxLength);

        b.Property(x => x.ContactPhone)
            .HasMaxLength(PropertyEntity.Constraints.ContactPhoneMaxLength);

        b.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}