using System.Security.Claims;
using helpdesk.Data;
using helpdesk.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RoleConstants = helpdesk.Data.IdentityConstants;

namespace helpdesk.Pages.Tickets;

public class IndexModel(ApplicationDbContext db, UserManager<IdentityUser> userManager) : PageModel
{
    public IList<Ticket> Tickets { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var userId = userManager.GetUserId(User)!;
        var query = db.Tickets.AsNoTracking();
        if (User.IsInRole(RoleConstants.AdministratorRole))
            Tickets = await query.OrderByDescending(t => t.UpdatedAt).ToListAsync();
        else if (User.IsInRole(RoleConstants.AgentRole))
            Tickets = await query.Where(t => t.AssignedAgentId == userId).OrderByDescending(t => t.UpdatedAt).ToListAsync();
        else
            Tickets = await query.Where(t => t.RequesterId == userId).OrderByDescending(t => t.UpdatedAt).ToListAsync();
    }
}
