using ANDtr.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace ANDtr.Web.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Notice> Notices => Set<Notice>();
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<EquipmentType> EquipmentTypes => Set<EquipmentType>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReviewNotice> ReviewNotices => Set<ReviewNotice>();
    public DbSet<SharedFinding> SharedFindings => Set<SharedFinding>();
    public DbSet<SharedNotice> SharedNotices => Set<SharedNotice>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<SearchSynonym> SearchSynonyms => Set<SearchSynonym>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        // Restrict avoids SQL Server multiple cascade paths and accidental data loss.
        foreach (var fk in b.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys())) fk.DeleteBehavior = DeleteBehavior.Restrict;
        b.Entity<Notice>().HasIndex(x => x.Reference).IsUnique();
        b.Entity<Manufacturer>().HasIndex(x => x.Name).IsUnique();
        b.Entity<EquipmentType>().HasIndex(x => x.Name).IsUnique();
        b.Entity<ReviewNotice>().HasIndex(x => new { x.ReviewId, x.NoticeId }).IsUnique();
        b.Entity<SharedNotice>().HasIndex(x => new { x.SharedFindingId, x.ReviewNoticeId }).IsUnique();
        b.Entity<SearchSynonym>().HasIndex(x => new { x.Term, x.Equivalent }).IsUnique();
        b.Entity<Review>().HasIndex(x => new { x.EmployeeId, x.UpdatedAt });
        b.Entity<SharedFinding>().HasIndex(x => x.CustomerId);
    }
}
