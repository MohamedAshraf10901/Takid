using Microsoft.EntityFrameworkCore;
using Takid.Core.Entities;
using Takid.Repository.Data.Configurations;

namespace Takid.Repository.Data;

public class TakidDbContext : DbContext
{
    public TakidDbContext(DbContextOptions<TakidDbContext> options) : base(options) { }

    public DbSet<Guard> Guards => Set<Guard>();
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<ShiftAssignment> ShiftAssignments => Set<ShiftAssignment>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(TakidDbContext).Assembly);
    }
}
