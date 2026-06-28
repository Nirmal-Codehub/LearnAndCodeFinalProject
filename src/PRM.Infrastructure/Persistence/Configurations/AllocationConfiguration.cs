using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Configurations;

public class AllocationConfiguration : IEntityTypeConfiguration<Allocation>
{
    public void Configure(EntityTypeBuilder<Allocation> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.UtilisationPercent).IsRequired();
        builder.Property(a => a.IsActive).HasDefaultValue(true);
        builder.Property(a => a.CreatedAt).IsRequired();
        builder.Property(a => a.UpdatedAt).IsRequired();

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Allocations_UtilisationPercent",
            "[UtilisationPercent] BETWEEN 1 AND 100"));

        builder.HasIndex(a => a.EmployeeId);
        builder.HasIndex(a => a.ProjectId);
        builder.HasIndex(a => new { a.IsActive, a.EmployeeId });

        builder.HasOne(a => a.Employee)
            .WithMany(e => e.Allocations)
            .HasForeignKey(a => a.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Project)
            .WithMany(p => p.Allocations)
            .HasForeignKey(a => a.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
