using System.Security.Claims;
using helpdesk.Data;
using helpdesk.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RoleConstants = helpdesk.Data.IdentityConstants;

namespace helpdesk.Pages.Tickets;

public class IndexModel(ApplicationDbContext db, UserManager<IdentityUser> userManager) : PageModel
{
    public IList<Ticket> Tickets { get; private set; } = [];
    public string CurrentUserId { get; private set; } = string.Empty;

    public async Task OnGetAsync()
    {
        CurrentUserId = userManager.GetUserId(User)!;
        var query = db.Tickets.AsNoTracking();
        if (User.IsInRole(RoleConstants.AdministratorRole))
            Tickets = await query.OrderByDescending(t => t.UpdatedAt).ToListAsync();
        else if (User.IsInRole(RoleConstants.AgentRole))
            Tickets = await query.Where(t => t.AssignedAgentId == CurrentUserId).OrderByDescending(t => t.UpdatedAt).ToListAsync();
        else
            Tickets = await query.Where(t => t.RequesterId == CurrentUserId).OrderByDescending(t => t.UpdatedAt).ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket is null) return NotFound();

        var userId = userManager.GetUserId(User);
        var canManage = User.IsInRole(RoleConstants.AdministratorRole) ||
            User.IsInRole(RoleConstants.AgentRole) && ticket.AssignedAgentId == userId;
        if (!canManage) return Forbid();

        var notifications = await db.Notifications.Where(n => n.TicketId == id).ToListAsync();
        db.Notifications.RemoveRange(notifications);
        db.Tickets.Remove(ticket);
        await db.SaveChangesAsync();
        return RedirectToPage();
    }
}
