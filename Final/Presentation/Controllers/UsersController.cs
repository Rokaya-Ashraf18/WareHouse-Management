using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Presentation.ViewModels;
using Presentation.Helpers;

[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    // modification
    public static readonly string[] AvailableRoles = AppRoles.All;
    // public static readonly string[] AvailableRoles = { "Admin", "Manager", "Storekeeper" };

    private readonly UserManager<IdentityUser> userManager;
    private readonly RoleManager<IdentityRole> roleManager;

    public UsersController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        this.userManager = userManager;
        this.roleManager = roleManager;
    }

    // GET: Users
    public async Task<IActionResult> Index()
    {
        var rows = new List<UserRowViewModel>();
        foreach (var user in userManager.Users.OrderBy(u => u.Email).ToList())
        {
            var roles = await userManager.GetRolesAsync(user);
            rows.Add(new UserRowViewModel
            {
                Id = user.Id,
                Email = user.Email ?? user.UserName ?? "",
                Role = roles.FirstOrDefault() ?? "—"
            });
        }
        return View(rows);
    }

    // GET: Users/Create
    [HttpGet]
    public IActionResult Create() => View(new CreateUserViewModel());

    // POST: Users/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserViewModel model)
    {
        if (!ModelState.IsValid || !AvailableRoles.Contains(model.Role))
        {
            if (!AvailableRoles.Contains(model.Role))
                ModelState.AddModelError(nameof(model.Role), "Choose a valid role.");
            return View(model);
        }

        var user = new IdentityUser { UserName = model.Email, Email = model.Email, EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
            return View(model);
        }

        if (!await roleManager.RoleExistsAsync(model.Role))
            await roleManager.CreateAsync(new IdentityRole(model.Role));
        await userManager.AddToRoleAsync(user, model.Role);

        TempData["Success"] = "User created successfully.";
        return RedirectToAction(nameof(Index));
    }

    // POST: Users/ChangeRole
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string id, string role)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null || !AvailableRoles.Contains(role))
            return NotFound();

        if (user.Id == userManager.GetUserId(User) && role != "Admin")
        {
            TempData["Error"] = "You cannot remove your own Admin role.";
            return RedirectToAction(nameof(Index));
        }

        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));

        var current = await userManager.GetRolesAsync(user);
        await userManager.RemoveFromRolesAsync(user, current);
        await userManager.AddToRoleAsync(user, role);

        TempData["Success"] = "Role updated.";
        return RedirectToAction(nameof(Index));
    }
}
