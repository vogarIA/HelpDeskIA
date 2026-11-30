using helpdesk.Data;
using helpdesk.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace helpdesk.Pages.Notifications;

public class IndexModel(ApplicationDbContext db, UserManager<IdentityUser> userManager) : PageModel
{
    public IList<AppNotification> Items { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Items = await db.Notifications.Where(n => n.UserId == userManager.GetUserId(User)).OrderByDescending(n => n.CreatedAt).ToListAsync();
        foreach (var item in Items.Where(item => !item.IsRead)) item.IsRead = true;
        await db.SaveChangesAsync();
    }
}
