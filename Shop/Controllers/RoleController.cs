using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shop.Models;
using Shop.ViewModels;

namespace Shop.Controllers;

[Authorize(Roles = "Admin")]
public class RoleController : Controller
{
    private readonly RoleManager<IdentityRole> roleManager;
    private readonly UserManager<User> userManager;

    public RoleController(RoleManager<IdentityRole> roleManager, UserManager<User> userManager)
    {
        this.roleManager = roleManager;
        this.userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        List<UserWithRole> users = new();

        foreach(User u in userManager.Users.ToList())
        {
            string role = (await userManager.GetRolesAsync(u)).ToList().FirstOrDefault() ?? "Роль не назначена";
            users.Add(new(u, role));
        }

        RoleIndexViewModel vm = new()
        {
            Users = users,
            Roles = roleManager.Roles.Select(r => r.Name!).ToList()
        };

        return View(vm);
    }

    public IActionResult Create() => View();
    [HttpPost]
    public async Task<IActionResult> Create(string roleName)
    {
        if (string.IsNullOrEmpty(roleName))
        {
            ModelState.AddModelError("", "Название роли обязательно");
        }
        if (await roleManager.RoleExistsAsync(roleName))
        {
            ModelState.AddModelError("", "Такая роль уже существует");
        }

        if (!ModelState.IsValid)
        {
            return View(roleName);
        }

        await roleManager.CreateAsync(new(roleName));
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(string roleName)
    {
        IdentityRole? role = await roleManager.FindByNameAsync(roleName);
        if (role == null) return new NotFoundObjectResult("Роль не найдена");
        return View(role);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(string roleName)
    {
        IdentityRole? role = await roleManager.FindByNameAsync(roleName);
        if (role == null) return new NotFoundObjectResult("Роль не найдена");

        await roleManager.DeleteAsync(role);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> SetRole(string userId)
    {
        User? user = await userManager.FindByIdAsync(userId);
        if (user == null) return new NotFoundObjectResult("Пользователь не найден");


        SetRoleViewModel vm = new()
        {
            UserId = userId,
            Email = user.Email!,
            SelectedRole = (await userManager.GetRolesAsync(user)).FirstOrDefault(),
            Roles = roleManager.Roles.Select(r => r.Name!).OrderBy(r => r).ToList()
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> SetRole(SetRoleViewModel vm)
    {
        var user = await userManager.FindByIdAsync(vm.UserId);
        if (user == null) return NotFound("Пользователь не найден");

        if (!ModelState.IsValid)
        {
            // важно заново наполнить поля для повторного рендера формы
            vm.Roles = roleManager.Roles.Select(r => r.Name!).OrderBy(r => r).ToList();
            vm.Email = user.Email!;
            return View(vm);
        }

        var currentRoles = await userManager.GetRolesAsync(user);
        if (currentRoles.Any())
            await userManager.RemoveFromRolesAsync(user, currentRoles);

        if (!string.IsNullOrWhiteSpace(vm.SelectedRole))
            await userManager.AddToRoleAsync(user, vm.SelectedRole);

        if (!string.IsNullOrWhiteSpace(vm.SelectedRole))
            await userManager.AddToRoleAsync(user, vm.SelectedRole);

        // если меняешь роль самому себе, можно обновить куку:
        // await signInManager.RefreshSignInAsync(user);

        return RedirectToAction(nameof(Index));
    }
}
