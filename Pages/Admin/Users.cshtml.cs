using helpdesk.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RoleConstants = helpdesk.Data.IdentityConstants;

namespace helpdesk.Pages.Admin;

[Authorize(Roles = RoleConstants.AdministratorRole)]
public class UsersModel(UserManager<IdentityUser> userManager) : PageModel
{
    public IList<IdentityUser> Users { get; private set; } = [];
    [BindProperty] public NewUserInput Input { get; set; } = new();
    public string? Message { get; private set; }

    public void OnGet() => LoadUsers();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) { LoadUsers(); return Page(); }
        var user = new IdentityUser { UserName = Input.Email, Email = Input.Email, EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, Input.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            LoadUsers();
            return Page();
        }
        await userManager.AddToRoleAsync(user, Input.Role);
        Message = "Usuario creado correctamente.";
        Input = new();
        LoadUsers();
        return Page();
    }

    private void LoadUsers() => Users = userManager.Users.OrderBy(user => user.Email).ToList();

    public class NewUserInput
    {
        [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.EmailAddress]
        public string Email { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.MinLength(6)]
        public string Password { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Required]
        public string Role { get; set; } = RoleConstants.RequesterRole;
    }
}
