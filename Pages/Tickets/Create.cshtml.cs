using helpdesk.Data;
using helpdesk.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace helpdesk.Pages.Tickets;

public class CreateModel(ApplicationDbContext db, UserManager<IdentityUser> userManager) : PageModel
{
    [BindProperty]
    public Ticket Ticket { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Ticket.RequesterId");
        if (!ModelState.IsValid) return Page();
        Ticket.RequesterId = userManager.GetUserId(User)!;
        Ticket.Status = TicketStatus.Abierto;
        Ticket.CreatedAt = Ticket.UpdatedAt = DateTime.UtcNow;
        db.Tickets.Add(Ticket);
        await db.SaveChangesAsync();
        return RedirectToPage("Details", new { id = Ticket.Id });
    }
}
