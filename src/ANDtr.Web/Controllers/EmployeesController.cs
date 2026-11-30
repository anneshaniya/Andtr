using ANDtr.Web.Data;
using ANDtr.Web.Models;
using ANDtr.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ANDtr.Web.Controllers;

[Authorize(Roles = "Employee")]
public class EmployeesController(UserManager<ApplicationUser> users, ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View((await users.GetUsersInRoleAsync("Employee")).OrderBy(u => u.DisplayName).ToList());

    [HttpGet]
    public IActionResult Create() => View(new EmployeeRegistrationInput());

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeRegistrationInput input)
    {
        if (string.IsNullOrWhiteSpace(input.DisplayName))
            ModelState.AddModelError(nameof(input.DisplayName), "Enter the employee's full name.");
        if (!ModelState.IsValid) return View(input);

        await using var transaction = await db.Database.BeginTransactionAsync();
        var email = input.Email.Trim();
        var employee = new ApplicationUser { UserName = email, Email = email, DisplayName = input.DisplayName.Trim() };
        var result = await users.CreateAsync(employee, input.Password);
        if (result.Succeeded) result = await users.AddToRoleAsync(employee, "Employee");
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return View(input);
        }
        await transaction.CommitAsync();
        TempData["Success"] = "Employee account created. They can now use Employee login.";
        return RedirectToAction(nameof(Index));
    }
}
