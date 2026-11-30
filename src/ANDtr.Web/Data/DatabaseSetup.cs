using ANDtr.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace ANDtr.Web.Data;
public static class DatabaseSetup
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config, bool demo)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var name in new[] { "Employee", "Customer" })
            if (!await roles.RoleExistsAsync(name)) Check(await roles.CreateAsync(new(name)));
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var email = config["Provision:Email"] ?? throw new InvalidOperationException("Set Provision__Email.");
        var role = config["Provision:Role"] ?? "Customer";
        if (role is not ("Employee" or "Customer")) throw new InvalidOperationException("Invalid role.");
        if (await users.FindByEmailAsync(email) is not null) throw new InvalidOperationException("User already exists; no role changes made.");
        var user = new ApplicationUser { UserName = email, Email = email, DisplayName = config["Provision:Name"] ?? email };
        Check(await users.CreateAsync(user, config["Provision:Password"] ?? throw new InvalidOperationException("Set Provision__Password.")));
        Check(await users.AddToRoleAsync(user, role));
        if (demo && !await db.Notices.AnyAsync())
        {
            var manufacturer = new Manufacturer { Name = "Demonstration Devices (fictional)" };
            foreach (var (title, type, severity) in new[] {
                ("DEMO: Pacemaker battery review", "Pacemaker", Severity.High),
                ("DEMO: Insulin pump keypad review", "Insulin pump", Severity.Medium),
                ("DEMO: Ventilator alarm review", "Ventilator", Severity.Critical) })
                db.Notices.Add(new Notice { Reference = "DEMO-" + type.Replace(" ", "-"), Title = title,
                    Manufacturer = manufacturer, EquipmentType = new() { Name = type }, Severity = severity,
                    NoticeDate = new DateTime(2026, 1, 1), Description = "Fictional teaching data. Not a real safety notice.",
                    HazardRisk = "Demonstration only.", RecommendedAction = "Consult the official source for real device guidance." });
            db.SearchSynonyms.Add(new() { Term = "pacer", Equivalent = "pacemaker" });
            await db.SaveChangesAsync();
        }
    }
    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
