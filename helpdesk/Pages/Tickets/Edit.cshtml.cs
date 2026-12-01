using helpdesk.Data;
using helpdesk.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RoleConstants = helpdesk.Data.IdentityConstants;

namespace helpdesk.Pages.Tickets;

public class EditModel(ApplicationDbContext db, UserManager<IdentityUser> userManager) : PageModel
{
    [BindProperty]
    public Ticket Ticket { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Ticket = await db.Tickets.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id) ?? null!;
        if (Ticket is null) return NotFound();
        if (!CanManage()) return Forbid();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket is null) return NotFound();
        if (!CanManage(ticket)) return Forbid();

        ModelState.Remove("Ticket.RequesterId");
        if (!ModelState.IsValid)
        {
            Ticket.Id = id;
            return Page();
        }

        ticket.Title = Ticket.Title;
        ticket.Description = Ticket.Description;
        ticket.Priority = Ticket.Priority;
        ticket.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToPage("Details", new { id });
    }

    private bool CanManage() => CanManage(Ticket);

    private bool CanManage(Ticket ticket) =>
        User.IsInRole(RoleConstants.AdministratorRole) ||
        User.IsInRole(RoleConstants.AgentRole) && ticket.AssignedAgentId == userManager.GetUserId(User);
}
