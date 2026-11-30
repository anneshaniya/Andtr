using ANDtr.Web.Data;
using ANDtr.Web.Models;
using ANDtr.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
namespace ANDtr.Tests;
public sealed class Scenario : IAsyncDisposable
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    private ServiceProvider provider = null!;
    public ApplicationDbContext Db { get; private set; } = null!;
    public UserManager<ApplicationUser> Users { get; private set; } = null!;
    public NoticeSearchService Search => new(Db);
    public ReviewService Reviews => new(Db);
    public SharingService Sharing => new(Db, Users);
    public CustomerService Customers => new(Db);
    public static async Task<Scenario> CreateAsync()
    {
        var s = new Scenario(); await s.connection.OpenAsync();
        var services = new ServiceCollection();
        services.AddLogging(); services.AddDbContext<ApplicationDbContext>(o => o.UseSqlite(s.connection));
        services.AddIdentityCore<ApplicationUser>().AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
        s.provider = services.BuildServiceProvider(); s.Db = s.provider.GetRequiredService<ApplicationDbContext>();
        await s.Db.Database.EnsureCreatedAsync(); s.Users = s.provider.GetRequiredService<UserManager<ApplicationUser>>();
        var roles = s.provider.GetRequiredService<RoleManager<IdentityRole>>();
        await roles.CreateAsync(new("Employee")); await roles.CreateAsync(new("Customer"));
        foreach (var id in new[] { "employee", "other-employee", "customer", "other-customer" }) {
            var u = new ApplicationUser { Id = id, UserName = id + "@example.test", Email = id + "@example.test", DisplayName = id };
            Assert.True((await s.Users.CreateAsync(u)).Succeeded);
            Assert.True((await s.Users.AddToRoleAsync(u, id.Contains("employee") ? "Employee" : "Customer")).Succeeded);
        }
        var maker = new Manufacturer { Name = "A Maker" }; var type = new EquipmentType { Name = "Pacemaker" };
        s.Db.Notices.AddRange(new Notice { Reference = "N1", Title = "Battery depletion", Description = "Pacemaker failure", Manufacturer = maker, EquipmentType = type, Severity = Severity.High, NoticeDate = new(2026, 1, 1) },
            new Notice { Reference = "N2", Title = "Alarm issue", Description = "Ventilator alarm", Manufacturer = new() { Name = "B Maker" }, EquipmentType = new() { Name = "Ventilator" }, Severity = Severity.Critical, NoticeDate = new(2026, 2, 1) });
        await s.Db.SaveChangesAsync(); return s;
    }
    public async ValueTask DisposeAsync() { await provider.DisposeAsync(); await connection.DisposeAsync(); }
}
