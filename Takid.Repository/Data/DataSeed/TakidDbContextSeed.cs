using Microsoft.EntityFrameworkCore;
using Takid.Core.Entities;
using Takid.Core.Enums;

namespace Takid.Repository.Data.DataSeed;

public static class TakidDbContextSeed
{
    public static async Task SeedAsync(TakidDbContext context)
    {
        await context.Database.MigrateAsync();

        if (!context.Sites.Any())
        {
            var sites = new List<Site>
            {
                new() { SiteName = "مجمع الرياض التجاري", Address = "شارع العليا", City = "الرياض", Latitude = 24.7136, Longitude = 46.6753, ClientName = "شركة الرياض للتجزئة" },
                new() { SiteName = "مستشفى المملكة", Address = "شارع التخصصي", City = "الرياض", Latitude = 24.6877, Longitude = 46.6821, ClientName = "مجموعة المملكة الطبية" },
                new() { SiteName = "برج جدة الأمني", Address = "طريق الكورنيش", City = "جدة", Latitude = 21.5433, Longitude = 39.1728, ClientName = "شركة جدة للأبراج" },
            };
            await context.Sites.AddRangeAsync(sites);
            await context.SaveChangesAsync();
        }

        if (!context.Guards.Any())
        {
            var guards = new List<Guard>
            {
                new() { FullName = "محمد أحمد العتيبي", NationalId = "1082345678", PhoneNumber = "0501234567", Email = "guard1@takid.com", Status = GuardStatus.Active, DateOfBirth = new DateTime(1990,3,15), HireDate = new DateTime(2022,1,10) },
                new() { FullName = "خالد سعد الغامدي", NationalId = "1073456789", PhoneNumber = "0512345678", Email = "guard2@takid.com", Status = GuardStatus.Active, DateOfBirth = new DateTime(1988,7,22), HireDate = new DateTime(2021,6,1) },
                new() { FullName = "عبدالله فهد القحطاني", NationalId = "1064567890", PhoneNumber = "0523456789", Email = "guard3@takid.com", Status = GuardStatus.Active, DateOfBirth = new DateTime(1995,11,5), HireDate = new DateTime(2023,3,20) },
                new() { FullName = "فيصل عمر الزهراني", NationalId = "1055678901", PhoneNumber = "0534567890", Email = "guard4@takid.com", Status = GuardStatus.OnLeave, DateOfBirth = new DateTime(1992,1,30), HireDate = new DateTime(2020,9,15) },
                new() { FullName = "سلطان ناصر الشهري", NationalId = "1046789012", PhoneNumber = "0545678901", Email = "guard5@takid.com", Status = GuardStatus.Active, DateOfBirth = new DateTime(1993,5,18), HireDate = new DateTime(2022,7,1) },
            };
            await context.Guards.AddRangeAsync(guards);
            await context.SaveChangesAsync();

            // Shifts
            var today = DateTime.Today;
            var g = context.Guards.ToList();
            var s = context.Sites.ToList();

            var shifts = new List<ShiftAssignment>
            {
                new() { GuardId = g[0].Id, SiteId = s[0].Id, ShiftDate = today, StartTime = new TimeSpan(8,0,0), EndTime = new TimeSpan(16,0,0), Status = ShiftStatus.Scheduled },
                new() { GuardId = g[1].Id, SiteId = s[0].Id, ShiftDate = today, StartTime = new TimeSpan(16,0,0), EndTime = new TimeSpan(0,0,0), Status = ShiftStatus.Scheduled },
                new() { GuardId = g[2].Id, SiteId = s[1].Id, ShiftDate = today, StartTime = new TimeSpan(8,0,0), EndTime = new TimeSpan(16,0,0), Status = ShiftStatus.Scheduled },
                new() { GuardId = g[3].Id, SiteId = s[1].Id, ShiftDate = today.AddDays(-1), StartTime = new TimeSpan(8,0,0), EndTime = new TimeSpan(16,0,0), Status = ShiftStatus.Completed },
                new() { GuardId = g[4].Id, SiteId = s[2].Id, ShiftDate = today, StartTime = new TimeSpan(0,0,0), EndTime = new TimeSpan(8,0,0), Status = ShiftStatus.Scheduled },
                new() { GuardId = g[0].Id, SiteId = s[1].Id, ShiftDate = today.AddDays(1), StartTime = new TimeSpan(8,0,0), EndTime = new TimeSpan(16,0,0), Status = ShiftStatus.Scheduled },
                new() { GuardId = g[1].Id, SiteId = s[2].Id, ShiftDate = today.AddDays(1), StartTime = new TimeSpan(16,0,0), EndTime = new TimeSpan(0,0,0), Status = ShiftStatus.Scheduled },
                new() { GuardId = g[2].Id, SiteId = s[0].Id, ShiftDate = today.AddDays(-2), StartTime = new TimeSpan(8,0,0), EndTime = new TimeSpan(16,0,0), Status = ShiftStatus.Completed },
                new() { GuardId = g[3].Id, SiteId = s[2].Id, ShiftDate = today.AddDays(-3), StartTime = new TimeSpan(8,0,0), EndTime = new TimeSpan(16,0,0), Status = ShiftStatus.Missed },
                new() { GuardId = g[4].Id, SiteId = s[0].Id, ShiftDate = today.AddDays(-1), StartTime = new TimeSpan(16,0,0), EndTime = new TimeSpan(0,0,0), Status = ShiftStatus.Completed },
            };
            await context.ShiftAssignments.AddRangeAsync(shifts);
            await context.SaveChangesAsync();

            // Attendance for completed shifts
            var completedShifts = context.ShiftAssignments.Include(sh => sh.Site).Where(sh => sh.Status == ShiftStatus.Completed).ToList();
            foreach (var sh in completedShifts)
            {
                context.AttendanceRecords.Add(new AttendanceRecord
                {
                    ShiftAssignmentId = sh.Id,
                    CheckInTime = sh.ShiftDate.Add(sh.StartTime),
                    CheckOutTime = sh.ShiftDate.Add(sh.EndTime == TimeSpan.Zero ? new TimeSpan(24,0,0) : sh.EndTime),
                    CheckInLatitude = sh.Site.Latitude + 0.0001,
                    CheckInLongitude = sh.Site.Longitude + 0.0001,
                    CheckOutLatitude = sh.Site.Latitude,
                    CheckOutLongitude = sh.Site.Longitude,
                });
            }
            await context.SaveChangesAsync();
        }
    }
}
