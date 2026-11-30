using ANDtr.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ANDtr.Web.Controllers;

[Authorize(Roles = "Employee")]
public class CustomersController(UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var customers = await users.GetUsersInRoleAsync("Customer");
        return View(customers.OrderBy(c => c.DisplayName).ThenBy(c => c.Email).ToList());
    }
}
