namespace Market.Infrastructure.Database.Configurations.Cleaning;

public sealed class JobNoteConfiguration : IEntityTypeConfiguration<JobNoteEntity>
{
    public void Configure(EntityTypeBuilder<JobNoteEntity> b)
    {
        b.ToTable("JobNotes");

        b.Property(x => x.Note)
            .IsRequired()
            .HasMaxLength(JobNoteEntity.Constraints.NoteMaxLength);

        b.HasOne(x => x.Job)
            .WithMany(x => x.Notes)
            .HasForeignKey(x => x.JobId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.AuthorUser)
            .WithMany()
            .HasForeignKey(x => x.AuthorUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}