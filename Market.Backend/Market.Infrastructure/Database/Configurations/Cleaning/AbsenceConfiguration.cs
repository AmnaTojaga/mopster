namespace Market.Infrastructure.Database.Configurations.Cleaning;

public sealed class AbsenceConfiguration : IEntityTypeConfiguration<AbsenceEntity>
{
    public void Configure(EntityTypeBuilder<AbsenceEntity> b)
    {
        b.ToTable("Absences", t => t.HasCheckConstraint("CK_Absences_Period", "[DateTo] >= [DateFrom]"));

        b.Property(x => x.Reason)
            .HasMaxLength(AbsenceEntity.Constraints.ReasonMaxLength);

        b.HasOne(x => x.Worker)
            .WithMany()
            .HasForeignKey(x => x.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}