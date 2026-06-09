using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Configurations;

public class ActivityTagConfiguration : IEntityTypeConfiguration<ActivityTag>
{
    public void Configure(EntityTypeBuilder<ActivityTag> builder)
    {
        builder.HasKey(at => at.Id);

        builder.Property(at => at.TagName).HasMaxLength(100).IsRequired();
        builder.Property(at => at.CreatedAt).IsRequired();

        builder.HasIndex(at => at.TimesheetEntryId);

        builder.HasOne(at => at.TimesheetEntry)
            .WithMany(te => te.ActivityTags)
            .HasForeignKey(at => at.TimesheetEntryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
