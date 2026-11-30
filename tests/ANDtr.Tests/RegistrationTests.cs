using System.Net;
using ANDtr.Web.Data;
using ANDtr.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
namespace ANDtr.Tests;
public class RegistrationTests
{
    [Theory]
    [InlineData("lowercase123!")]
    [InlineData("UPPERCASE123!")]
    [InlineData("MissingDigits!Ab")]
    [InlineData("MissingSymbol123Ab")]
    public async Task EachPasswordComplexityRequirementIsEnforcedOnServer(string password)
    {
        using var app=new TestApp();await app.SeedAsync();using var client=app.Browser();
        var response=await Register(client,"policy@example.test",password,password);
        Assert.Equal(HttpStatusCode.OK,response.StatusCode);
        using var scope=app.Services.CreateScope();
        Assert.Null(await scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>().FindByEmailAsync("policy@example.test"));
    }
    private static async Task<HttpResponseMessage> Register(HttpClient client,string email,string password,string confirm)
    {
        var token=await TestApp.TokenAsync(client,"/Account/Register");
        return await client.PostAsync("/Account/Register",new FormUrlEncodedContent(new Dictionary<string,string>{
            ["Email"]=email,["Password"]=password,["ConfirmPassword"]=confirm,["Role"]="Employee",["__RequestVerificationToken"]=token}));
    }
    [Fact] public async Task RegistrationCreatesOnlyCustomerWithHashedPasswordAndCanLogIn()
    {
        using var app=new TestApp();await app.SeedAsync();using var client=app.Browser();
        var response=await Register(client,"new.person@another-domain.test",app.Password,app.Password);
        Assert.Equal(HttpStatusCode.Redirect,response.StatusCode);Assert.Contains("accountType=Customer",response.Headers.Location!.ToString());
        using var scope=app.Services.CreateScope();var users=scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user=await users.FindByEmailAsync("new.person@another-domain.test");Assert.NotNull(user);
        Assert.Equal(new[]{"Customer"},await users.GetRolesAsync(user));Assert.NotEqual(app.Password,user.PasswordHash);
        Assert.True(await users.CheckPasswordAsync(user,app.Password));
        Assert.Equal(HttpStatusCode.Redirect,(await client.GetAsync("/Customer/Dashboard")).StatusCode);
        var token=await TestApp.TokenAsync(client,"/Account/Login?accountType=Customer");
        response=await client.PostAsync("/Account/Login",new FormUrlEncodedContent(new Dictionary<string,string>{
            ["Email"]=user.Email!,["Password"]=app.Password,["AccountType"]="Customer",["__RequestVerificationToken"]=token}));
        Assert.Equal("/Customer/Dashboard",response.Headers.Location!.ToString());
        Assert.Equal(HttpStatusCode.OK,(await client.GetAsync("/Customer/Dashboard")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await client.GetAsync("/Reviews")).StatusCode);
    }
    [Fact] public async Task ConfirmationMismatchDoesNotCreateAnAccount()
    {
        using var app=new TestApp();await app.SeedAsync();using var client=app.Browser();
        var response=await Register(client,"mismatch@example.test",app.Password,"different-password");
        Assert.Contains("Passwords do not match",await response.Content.ReadAsStringAsync());
        using var scope=app.Services.CreateScope();Assert.Null(await scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>().FindByEmailAsync("mismatch@example.test"));
    }
    [Theory]
    [InlineData("not-an-email",true)]
    [InlineData("weak@example.test",false)]
    public async Task InvalidEmailOrWeakPasswordIsRejected(string email,bool strong)
    {
        using var app=new TestApp();await app.SeedAsync();using var client=app.Browser();var password=strong?app.Password:"weak";
        var response=await Register(client,email,password,password);Assert.Equal(HttpStatusCode.OK,response.StatusCode);
        using var scope=app.Services.CreateScope();Assert.Equal(4,await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Users.CountAsync());
    }
    [Fact] public async Task DuplicateEmailDoesNotCreateAnotherUser()
    {
        using var app=new TestApp();await app.SeedAsync();using var client=app.Browser();
        var response=await Register(client,"CUSTOMER@example.test",app.Password,app.Password);
        Assert.Equal(HttpStatusCode.OK,response.StatusCode);
        using var scope=app.Services.CreateScope();Assert.Equal(4,await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Users.CountAsync());
    }
    [Fact] public async Task RegistrationRequiresAntiforgeryToken()
    {
        using var app=new TestApp();await app.SeedAsync();using var client=app.Browser();
        var response=await client.PostAsync("/Account/Register",new FormUrlEncodedContent(new Dictionary<string,string>{
            ["Email"]="csrf@example.test",["Password"]=app.Password,["ConfirmPassword"]=app.Password}));
        Assert.Equal(HttpStatusCode.BadRequest,response.StatusCode);
    }
    [Fact] public async Task CustomerAndEmployeeLoginPagesExposeCorrectOptions()
    {
        using var app=new TestApp();await app.SeedAsync();using var client=app.Browser();
        var response=await client.GetAsync("/Account/CustomerLogin");Assert.Contains("accountType=Customer",response.Headers.Location!.ToString());
        var html=await client.GetStringAsync(response.Headers.Location);Assert.Contains("Create a customer account",html);
        response=await client.GetAsync("/Account/EmployeeLogin");Assert.Contains("accountType=Employee",response.Headers.Location!.ToString());
        html=await client.GetStringAsync(response.Headers.Location);Assert.Contains("Employee login",html);Assert.DoesNotContain("Create a customer account",html);
    }
}
