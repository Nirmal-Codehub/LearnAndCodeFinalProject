using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Configurations;

public class TimesheetEntryConfiguration : IEntityTypeConfiguration<TimesheetEntry>
{
    public void Configure(EntityTypeBuilder<TimesheetEntry> builder)
    {
        builder.HasKey(te => te.Id);

        builder.Property(te => te.HoursWorked).HasColumnType("decimal(5,2)").IsRequired();
        builder.Property(te => te.CreatedAt).IsRequired();

        builder.HasIndex(te => te.TimesheetId);
        builder.HasIndex(te => te.ProjectId);

        builder.HasOne(te => te.Timesheet)
            .WithMany(t => t.Entries)
            .HasForeignKey(te => te.TimesheetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(te => te.Project)
            .WithMany(p => p.TimesheetEntries)
            .HasForeignKey(te => te.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
