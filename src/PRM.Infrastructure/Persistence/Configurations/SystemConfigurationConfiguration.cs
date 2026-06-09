using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PRM.Domain.Entities;

namespace PRM.Infrastructure.Persistence.Configurations;

public class SystemConfigurationConfiguration : IEntityTypeConfiguration<SystemConfiguration>
{
    public void Configure(EntityTypeBuilder<SystemConfiguration> builder)
    {
        builder.HasKey(sc => sc.Id);

        builder.Property(sc => sc.Key).HasMaxLength(100).IsRequired();
        builder.Property(sc => sc.Value).HasMaxLength(1000).IsRequired();
        builder.Property(sc => sc.UpdatedAt).IsRequired();

        builder.HasIndex(sc => sc.Key).IsUnique();

        builder.HasOne(sc => sc.UpdatedBy)
            .WithMany()
            .HasForeignKey(sc => sc.UpdatedById)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);
    }
}
