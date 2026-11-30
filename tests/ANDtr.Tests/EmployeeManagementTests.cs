using System.Net;
using ANDtr.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace ANDtr.Tests;

public class EmployeeManagementTests
{
    [Fact]
    public async Task EmployeeCanCreateEmployeeAndDuplicateEmailIsRejected()
    {
        using var app = new TestApp(); await app.SeedAsync();
        using var client = app.Browser(); await app.LoginAsync(client, "employee");
        var token = await TestApp.TokenAsync(client, "/Employees/Create");
        var fields = new Dictionary<string, string> {
            ["DisplayName"] = "New colleague", ["Email"] = "colleague@example.test",
            ["Password"] = app.Password, ["ConfirmPassword"] = app.Password,
            ["__RequestVerificationToken"] = token
        };
        var response = await client.PostAsync("/Employees/Create", new FormUrlEncodedContent(fields));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("New colleague", await client.GetStringAsync("/Employees"));
        using (var scope = app.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = await users.FindByEmailAsync("colleague@example.test");
            Assert.NotNull(user);
            Assert.True(await users.IsInRoleAsync(user, "Employee"));
            Assert.False(await users.IsInRoleAsync(user, "Customer"));
            Assert.True(await users.CheckPasswordAsync(user, app.Password));
        }
        response = await client.PostAsync("/Employees/Create", new FormUrlEncodedContent(fields));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("already", await response.Content.ReadAsStringAsync());
        fields["Email"] = "weak@example.test"; fields["Password"] = fields["ConfirmPassword"] = "weak";
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsync("/Employees/Create", new FormUrlEncodedContent(fields))).StatusCode);
        using var verify = app.Services.CreateScope();
        Assert.Null(await verify.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>().FindByEmailAsync("weak@example.test"));
    }

    [Fact]
    public async Task CustomersAndAnonymousCannotManageEmployeesAndPostRequiresToken()
    {
        using var app = new TestApp(); await app.SeedAsync();
        using var client = app.Browser();
        Assert.Equal(HttpStatusCode.Redirect, (await client.GetAsync("/Employees/Create")).StatusCode);
        await app.LoginAsync(client, "customer");
        foreach (var path in new[] { "/Employees", "/Employees/Create" })
        {
            var response = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains("/Account/Denied", response.Headers.Location!.ToString());
        }
        var token = await TestApp.TokenAsync(client, "/Customer/Dashboard");
        var denied = await client.PostAsync("/Employees/Create", new FormUrlEncodedContent(new Dictionary<string,string> { ["__RequestVerificationToken"] = token }));
        Assert.Equal(HttpStatusCode.Redirect, denied.StatusCode);
        Assert.Contains("/Account/Denied", denied.Headers.Location!.ToString());
        using var employee = app.Browser(); await app.LoginAsync(employee, "employee");
        Assert.Equal(HttpStatusCode.BadRequest, (await employee.PostAsync("/Employees/Create", new FormUrlEncodedContent(new Dictionary<string,string>()))).StatusCode);
    }
}
