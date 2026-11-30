using System.Net;

namespace ANDtr.Tests;

public class CustomerDirectoryTests
{
    [Fact]
    public async Task DirectoryListsRegisteredCustomersAndRequiresEmployee()
    {
        using var app = new TestApp();
        await app.SeedAsync();
        using var employee = app.Browser();
        await app.LoginAsync(employee, "employee");
        var html = await employee.GetStringAsync("/Customers");
        Assert.Contains("customer@example.test", html);
        Assert.Contains("other-customer@example.test", html);
        Assert.DoesNotContain("employee@example.test", html);
        Assert.Contains("data-customer-card", html);

        using var anonymous = app.Browser();
        var login = await anonymous.GetAsync("/Customers");
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
        Assert.Contains("/Account/Login", login.Headers.Location!.ToString());

        using var customer = app.Browser();
        await app.LoginAsync(customer, "customer");
        var denied = await customer.GetAsync("/Customers");
        Assert.Equal(HttpStatusCode.Redirect, denied.StatusCode);
        Assert.Contains("/Account/Denied", denied.Headers.Location!.ToString());
        Assert.DoesNotContain("Customers</a>", await customer.GetStringAsync("/Customer/Dashboard"));
    }
}
