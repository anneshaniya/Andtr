using System.Net;
using System.Text.RegularExpressions;
using ANDtr.Web.Data;
using ANDtr.Web.Models;
using ANDtr.Web.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
namespace ANDtr.Tests;

public sealed class TestApp : WebApplicationFactory<Program>
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    public string Password { get; } = Guid.NewGuid().ToString("N") + "aA1!";
    public int ReviewId { get; private set; }
    public int RowId { get; private set; }
    public int FindingId { get; private set; }
    protected override void ConfigureWebHost(IWebHostBuilder b)
    {
        connection.Open();
        b.UseEnvironment("Development").UseSetting("ConnectionStrings:DefaultConnection", "unused-test-connection");
        b.ConfigureLogging(logging => logging.ClearProviders().AddConsole());
        b.ConfigureServices(services => {
            services.AddDataProtection().UseEphemeralDataProtectionProvider();
            services.RemoveAll<ApplicationDbContext>();
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
            services.AddDbContext<ApplicationDbContext>(o => o.UseSqlite(connection));
        });
    }
    public async Task SeedAsync()
    {
        using var scope = Services.CreateScope(); var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Employee", "Customer" }) Assert.True((await roles.CreateAsync(new(role))).Succeeded);
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var id in new[] { "employee", "other-employee", "customer", "other-customer" }) {
            var u = new ApplicationUser { Id = id, UserName = id + "@example.test", Email = id + "@example.test", DisplayName = id };
            Assert.True((await users.CreateAsync(u, Password)).Succeeded);
            Assert.True((await users.AddToRoleAsync(u, id.Contains("employee") ? "Employee" : "Customer")).Succeeded);
        }
        db.Notices.Add(new Notice { Reference = "HTTP-DEMO", Title = "Demonstration notice", Description = "Example body",
            Manufacturer = new() { Name = "Example Maker" }, EquipmentType = new() { Name = "Pump" } }); await db.SaveChangesAsync();
        var reviews = scope.ServiceProvider.GetRequiredService<ReviewService>();
        var r = await reviews.CreateAsync("employee", new() { Title = "HTTP review" }); ReviewId = r.Id;
        await reviews.AddAsync(r.Id, "employee", [1]); RowId = r.Notices[0].Id;
        await reviews.SaveAnalysisAsync(RowId, "employee", new() { EmployeeNote = "SHARED COMMENT", AnalysisFinding = "SHARED ANALYSIS" });
        FindingId = (await scope.ServiceProvider.GetRequiredService<SharingService>().ShareAsync("employee", new() {
            ReviewId = r.Id, CustomerId = "customer", SelectedIds = [RowId] }))!.Value;
        await reviews.SaveAnalysisAsync(RowId, "employee", new() { EmployeeNote = "SECRET PRIVATE UPDATE" });
    }
    public HttpClient Browser() => CreateClient(new() { BaseAddress = new("https://localhost"), AllowAutoRedirect = false });
    public static async Task<string> TokenAsync(HttpClient client, string path)
    {
        var html = await client.GetStringAsync(path);
        return WebUtility.HtmlDecode(Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value);
    }
    public async Task LoginAsync(HttpClient client, string user)
    {
        var accountType = user.Contains("employee") ? "Employee" : "Customer";
        var token = await TokenAsync(client, "/Account/Login?accountType=" + accountType); Assert.NotEmpty(token);
        var response = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string,string> {
            ["Email"] = user + "@example.test", ["Password"] = Password, ["AccountType"] = accountType, ["__RequestVerificationToken"] = token }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }
    protected override void Dispose(bool disposing) { base.Dispose(disposing); if (disposing) connection.Dispose(); }
}

public class HttpSecurityTests
{
    [Fact] public async Task DeletingPrivateAnalysisIsOwnerOnlyAndKeepsPublishedSnapshot()
    {
        using var app = new TestApp(); await app.SeedAsync(); using var owner=app.Browser();using var other=app.Browser();
        await app.LoginAsync(other,"other-employee");var token=await TestApp.TokenAsync(other,"/Reviews");
        Assert.Equal(HttpStatusCode.NotFound,(await other.PostAsync($"/Notices/ClearAnalysis/{app.RowId}",new FormUrlEncodedContent(new Dictionary<string,string>{{"__RequestVerificationToken",token}}))).StatusCode);
        await app.LoginAsync(owner,"employee");token=await TestApp.TokenAsync(owner,"/Notices");
        Assert.Equal(HttpStatusCode.Redirect,(await owner.PostAsync($"/Notices/ClearAnalysis/{app.RowId}",new FormUrlEncodedContent(new Dictionary<string,string>{{"__RequestVerificationToken",token}}))).StatusCode);
        using var scope=app.Services.CreateScope();var db=scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.Equal("",(await db.ReviewNotices.FindAsync(app.RowId))!.EmployeeNote);
        Assert.Equal("SHARED COMMENT",(await db.SharedNotices.SingleAsync()).EmployeeNote);
    }
    [Fact] public async Task WrongSignInTypeDoesNotLeaveAnAuthenticatedSession()
    {
        using var app=new TestApp();await app.SeedAsync();using var client=app.Browser();
        var token=await TestApp.TokenAsync(client,"/Account/Login?accountType=Employee");
        var response=await client.PostAsync("/Account/Login",new FormUrlEncodedContent(new Dictionary<string,string>{
            ["Email"]="customer@example.test",["Password"]=app.Password,["AccountType"]="Employee",["__RequestVerificationToken"]=token}));
        Assert.Contains("does not match",await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.Redirect,(await client.GetAsync("/Customer/Dashboard")).StatusCode);
    }
    [Fact] public async Task EmployeeCanCreateSaveAndAnalyseThroughRealForms()
    {
        using var app = new TestApp(); await app.SeedAsync(); using var client = app.Browser(); await app.LoginAsync(client, "employee");
        var token = await TestApp.TokenAsync(client, "/Reviews/Create");
        var response = await client.PostAsync("/Reviews/Create", new FormUrlEncodedContent(new Dictionary<string,string> {
            ["Title"] = "Form-created review", ["Description"] = "", ["__RequestVerificationToken"] = token }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var path = response.Headers.Location!.ToString(); var id = int.Parse(path.Split('/').Last());
        token = await TestApp.TokenAsync(client, path);
        response = await client.PostAsync($"/Reviews/Add/{id}", new FormUrlEncodedContent(new Dictionary<string,string> {
            ["selectedIds"] = "1", ["__RequestVerificationToken"] = token }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        using var scope = app.Services.CreateScope(); var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var row = await db.ReviewNotices.SingleAsync(n => n.ReviewId == id);
        token = await TestApp.TokenAsync(client, $"/Notices/Analysis/{row.Id}");
        response = await client.PostAsync($"/Notices/Analysis/{row.Id}", new FormUrlEncodedContent(new Dictionary<string,string> {
            ["GroupName"] = "Battery", ["Priority"] = "High", ["EmployeeNote"] = "", ["AnalysisFinding"] = "Form analysis", ["__RequestVerificationToken"] = token }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var html = await client.GetStringAsync($"/Notices/Analysis/{row.Id}"); Assert.Contains("Form analysis", html);
        html = await client.GetStringAsync(path); Assert.Contains("Battery", html);
    }
    [Fact] public async Task RepeatedInvalidPasswordsLockAccountAndLogoutEndsSession()
    {
        using var app = new TestApp(); await app.SeedAsync(); using var client = app.Browser();
        for (var i = 0; i < 5; i++) {
            var token = await TestApp.TokenAsync(client, "/Account/Login");
            await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string,string> {
                ["Email"] = "employee@example.test", ["Password"] = "wrong", ["__RequestVerificationToken"] = token }));
        }
        using var scope = app.Services.CreateScope(); var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        Assert.True(await users.IsLockedOutAsync((await users.FindByIdAsync("employee"))!));
        await app.LoginAsync(client, "customer");
        var logoutToken = await TestApp.TokenAsync(client, "/Customer/Dashboard");
        Assert.Equal(HttpStatusCode.Redirect, (await client.PostAsync("/Account/Logout", new FormUrlEncodedContent(new Dictionary<string,string> { ["__RequestVerificationToken"] = logoutToken }))).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await client.GetAsync("/Customer/Dashboard")).StatusCode);
    }
    [Fact] public async Task EmployeeMustAuthenticateAndPostsRequireAntiforgery()
    {
        using var app = new TestApp(); await app.SeedAsync(); using var client = app.Browser();
        var response = await client.GetAsync("/Notices"); Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("https://localhost/Account/Login", response.Headers.Location!.ToString());
        await app.LoginAsync(client, "employee");
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Notices")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsync("/Reviews/Create", new FormUrlEncodedContent(new Dictionary<string,string> { ["Title"] = "Forged" }))).StatusCode);
    }
    [Fact] public async Task CustomerCannotOpenEmployeeRoutesOrOtherRecipientsFinding()
    {
        using var app = new TestApp(); await app.SeedAsync(); using var client = app.Browser(); await app.LoginAsync(client, "other-customer");
        Assert.Equal(HttpStatusCode.Redirect, (await client.GetAsync("/Reviews")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/Customer/Details/{app.FindingId}")).StatusCode);
        var token = await TestApp.TokenAsync(client, "/Customer/Dashboard");
        // Dashboard has the global sign-out form, so it supplies a valid antiforgery token.
        Assert.Equal(HttpStatusCode.NotFound, (await client.PostAsync($"/Customer/Comment/{app.FindingId}", new FormUrlEncodedContent(new Dictionary<string,string> {
            ["Body"] = "Intrusion", ["__RequestVerificationToken"] = token }))).StatusCode);
    }
    [Fact] public async Task RenderedCustomerPageDoesNotLeakPrivateRevisionAndEscapesComments()
    {
        using var app = new TestApp(); await app.SeedAsync(); using var client = app.Browser(); await app.LoginAsync(client, "customer");
        var path = $"/Customer/Details/{app.FindingId}";
        var html = await client.GetStringAsync(path); Assert.Contains("SHARED COMMENT", html); Assert.DoesNotContain("SECRET PRIVATE UPDATE", html);
        var token = await TestApp.TokenAsync(client, path);
        Assert.Equal(HttpStatusCode.Redirect, (await client.PostAsync($"/Customer/Comment/{app.FindingId}", new FormUrlEncodedContent(new Dictionary<string,string> {
            ["Body"] = "<script>alert(1)</script>", ["__RequestVerificationToken"] = token }))).StatusCode);
        html = await client.GetStringAsync(path); Assert.DoesNotContain("<script>alert(1)</script>", html); Assert.Contains("&lt;script&gt;", html);
    }
    [Fact] public async Task WorkspaceAndReportAreOwnerOnlyAndViewsRender()
    {
        using var app = new TestApp(); await app.SeedAsync(); using var client = app.Browser(); await app.LoginAsync(client, "employee");
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/")).StatusCode);
        foreach (var path in new[] { "/Reviews", "/Reviews/Create", $"/Reviews/Edit/{app.ReviewId}", "/Notices", "/Notices?Layout=table", "/Notices/Details/1", $"/Notices/Analysis/{app.RowId}", $"/Sharing/Index/{app.ReviewId}", "/Feedback", $"/Reports/Index/{app.ReviewId}", $"/Reports/Preview/{app.ReviewId}", "/Account/Profile", "/Account/Help" })
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(path)).StatusCode);
        Assert.Contains("SECRET PRIVATE UPDATE", await client.GetStringAsync($"/Reports/Download/{app.ReviewId}"));
        using var other = app.Browser(); await app.LoginAsync(other, "other-employee");
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/Reviews/Edit/{app.ReviewId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/Reports/Download/{app.ReviewId}")).StatusCode);
    }
    [Fact] public async Task InvalidCredentialsFailAndExternalReturnUrlIsIgnored()
    {
        using var app = new TestApp(); await app.SeedAsync(); using var client = app.Browser();
        var token = await TestApp.TokenAsync(client, "/Account/Login");
        var response = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string,string> {
            ["Email"] = "employee@example.test", ["Password"] = "wrong", ["__RequestVerificationToken"] = token }));
        Assert.Contains("Unable to sign in", await response.Content.ReadAsStringAsync());
        token = await TestApp.TokenAsync(client, "/Account/Login");
        response = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string,string> {
            ["Email"] = "employee@example.test", ["Password"] = app.Password, ["AccountType"] = "Employee", ["ReturnUrl"] = "https://example.org", ["__RequestVerificationToken"] = token }));
        Assert.Equal("/", response.Headers.Location!.ToString());
    }
}
