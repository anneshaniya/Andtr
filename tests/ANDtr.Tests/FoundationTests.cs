using ANDtr.Web.Data;
using ANDtr.Web.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
namespace ANDtr.Tests;
public class FoundationTests
{
    [Fact]
    public async Task SchemaEnforcesUniqueReviewNoticeAndForeignKeys()
    {
        await using var c = new SqliteConnection("Data Source=:memory:");
        await c.OpenAsync();
        await using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(c).Options);
        await db.Database.EnsureCreatedAsync();
        var user = new ApplicationUser { Id = "owner", DisplayName = "Owner", UserName = "owner" };
        var notice = new Notice { Reference = "REF", Title = "Example", Manufacturer = new() { Name = "Maker" }, EquipmentType = new() { Name = "Pump" } };
        var review = new Review { Employee = user, Title = "Review" };
        db.AddRange(notice, review);
        await db.SaveChangesAsync();
        db.ReviewNotices.Add(new() { Notice = notice, Review = review });
        await db.SaveChangesAsync();
        db.ReviewNotices.Add(new() { Notice = notice, Review = review });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        db.ChangeTracker.Clear();
        db.ReviewNotices.Add(new() { ReviewId = 999, NoticeId = notice.Id });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }
}
