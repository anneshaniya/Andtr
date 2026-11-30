using ANDtr.Web.Data;
using ANDtr.Web.Models;
using ANDtr.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
namespace ANDtr.Tests;
public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ANDTR_SQL_TEST_CONNECTION")))
            Skip = "Set ANDTR_SQL_TEST_CONNECTION to run against an isolated SQL Server verification database.";
    }
}
public class SqlServerTests
{
    [SqlServerFact]
    public async Task MigrationAndReviewSharingWorkflowRunOnSqlServer()
    {
        // Always create a fresh named database. Never alter a user's existing application DB.
        var connection = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("ANDTR_SQL_TEST_CONNECTION")) {
            InitialCatalog = "ANDtr_Verification_" + Guid.NewGuid().ToString("N") };
        var services = new ServiceCollection(); services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(connection.ConnectionString));
        services.AddIdentityCore<ApplicationUser>().AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
        await using var provider = services.BuildServiceProvider();
        var db = provider.GetRequiredService<ApplicationDbContext>(); await db.Database.MigrateAsync();
        Assert.Contains("20261126000000_CustomerFeedbackReadAt", await db.Database.GetAppliedMigrationsAsync());
        db.Users.AddRange(new ApplicationUser { Id = "owner", UserName = "owner", NormalizedUserName = "OWNER", DisplayName = "Owner" },
            new ApplicationUser { Id = "recipient", UserName = "recipient", NormalizedUserName = "RECIPIENT", DisplayName = "Recipient" });
        db.Notices.Add(new Notice { Reference = "SQL-VERIFY", Title = "Battery review", Description = "Pump battery", NoticeDate = new(2026, 1, 1),
            Manufacturer = new() { Name = "SQL Demo" }, EquipmentType = new() { Name = "Pump" }, Severity = Severity.High });
        await db.SaveChangesAsync();
        var roles = provider.GetRequiredService<RoleManager<IdentityRole>>(); await roles.CreateAsync(new("Customer"));
        var users = provider.GetRequiredService<UserManager<ApplicationUser>>(); await users.AddToRoleAsync((await users.FindByIdAsync("recipient"))!, "Customer");
        var reviews = new ReviewService(db); var r = await reviews.CreateAsync("owner", new() { Title = "SQL review" });
        Assert.True(await reviews.AddAsync(r.Id, "owner", [1]));
        Assert.True(await reviews.SaveAnalysisAsync(r.Notices[0].Id, "owner", new() { EmployeeNote = "SQL analysis" }));
        var search = await new NoticeSearchService(db).SearchAsync(new() { Keyword = "battery", From = new(2026, 1, 1), To = new(2026, 1, 1), Severity = Severity.High });
        Assert.Single(search.Results);
        var id = await new SharingService(db, users).ShareAsync("owner", new() { ReviewId = r.Id, CustomerId = "recipient", SelectedIds = [r.Notices[0].Id] });
        Assert.NotNull(id); var customers = new CustomerService(db);
        Assert.True(await customers.CommentAsync(id.Value, "recipient", "SQL feedback"));
        Assert.Null(await customers.GetAsync(id.Value, "owner"));
        Assert.Single((await customers.GetAsync(id.Value, "recipient"))!.Comments);
        var feedback = Assert.Single((await new SharingService(db, users).FeedbackAsync("owner")).Single().Comments);
        Assert.Null(feedback.ReadAt);
        await new SharingService(db, users).MarkFeedbackReadAsync(id.Value, "owner", [feedback.Id]);
        Assert.NotNull(await db.Comments.Where(c => c.Id == feedback.Id).Select(c => c.ReadAt).SingleAsync());
        Console.WriteLine("SQL Server verification database retained: " + connection.InitialCatalog);
    }
}
