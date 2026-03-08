using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Takid.Core.Entities;

namespace Takid.Repository.Data.Configurations;

public class GuardConfigurations : IEntityTypeConfiguration<Guard>
{
    public void Configure(EntityTypeBuilder<Guard> builder)
    {
        builder.HasIndex(g => g.NationalId).IsUnique();
        builder.Property(g => g.NationalId).HasMaxLength(10).IsRequired();
        builder.Property(g => g.FullName).HasMaxLength(100).IsRequired();
        builder.Property(g => g.Email).HasMaxLength(200);
        builder.Property(g => g.PhoneNumber).HasMaxLength(15);
        builder.Property(g => g.Status).HasConversion<string>();
    }
}

public class SiteConfigurations : IEntityTypeConfiguration<Site>
{
    public void Configure(EntityTypeBuilder<Site> builder)
    {
        builder.Property(s => s.SiteName).HasMaxLength(100).IsRequired();
        builder.Property(s => s.City).HasMaxLength(50).IsRequired();
        builder.Property(s => s.ClientName).HasMaxLength(100).IsRequired();
    }
}

public class ShiftAssignmentConfigurations : IEntityTypeConfiguration<ShiftAssignment>
{
    public void Configure(EntityTypeBuilder<ShiftAssignment> builder)
    {
        builder.Property(s => s.Status).HasConversion<string>();

        builder.HasOne(s => s.Guard)
               .WithMany(g => g.ShiftAssignments)
               .HasForeignKey(s => s.GuardId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Site)
               .WithMany(si => si.ShiftAssignments)
               .HasForeignKey(s => s.SiteId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class AttendanceRecordConfigurations : IEntityTypeConfiguration<AttendanceRecord>
{
    public void Configure(EntityTypeBuilder<AttendanceRecord> builder)
    {
        builder.HasOne(a => a.ShiftAssignment)
               .WithOne(s => s.AttendanceRecord)
               .HasForeignKey<AttendanceRecord>(a => a.ShiftAssignmentId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(a => a.TotalHours); // computed, not stored
    }
}
