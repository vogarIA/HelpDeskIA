using helpdesk.Data;
using helpdesk.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RoleConstants = helpdesk.Data.IdentityConstants;

namespace helpdesk.Pages.Tickets;

public class DetailsModel(ApplicationDbContext db, UserManager<IdentityUser> userManager) : PageModel
{
    public Ticket Ticket { get; private set; } = null!;
    public IList<IdentityUser> Agents { get; private set; } = [];
    [BindProperty] public string CommentText { get; set; } = string.Empty;
    [BindProperty] public TicketStatus NewStatus { get; set; }
    [BindProperty] public string? AssignedAgentId { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!await LoadAsync(id)) return NotFound();
        if (!CanAccess()) return Forbid();
        await LoadAgentsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostCommentAsync(int id)
    {
        if (!await LoadAsync(id)) return NotFound();
        if (!CanAccess() || Ticket.Status == TicketStatus.Cerrado) return Forbid();
        if (string.IsNullOrWhiteSpace(CommentText)) { ModelState.AddModelError(nameof(CommentText), "El comentario es obligatorio."); await LoadAgentsAsync(); return Page(); }
        db.TicketComments.Add(new TicketComment { TicketId = id, AuthorId = userManager.GetUserId(User)!, Text = CommentText.Trim() });
        Ticket.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostStatusAsync(int id)
    {
        if (!await LoadAsync(id)) return NotFound();
        if (!CanManage()) return Forbid();
        if (!Enum.IsDefined(NewStatus)) return BadRequest();
        Ticket.Status = NewStatus;
        Ticket.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostAssignAsync(int id)
    {
        if (!await LoadAsync(id)) return NotFound();
        if (!CanManage() || string.IsNullOrWhiteSpace(AssignedAgentId)) return Forbid();
        var agent = await userManager.FindByIdAsync(AssignedAgentId);
        if (agent is null || !await userManager.IsInRoleAsync(agent, RoleConstants.AgentRole)) return BadRequest();
        Ticket.AssignedAgentId = agent.Id;
        Ticket.UpdatedAt = DateTime.UtcNow;
        db.Notifications.Add(new AppNotification { UserId = agent.Id, TicketId = id, Message = $"Se te ha asignado el ticket «{Ticket.Title}»." });
        await db.SaveChangesAsync();
        return RedirectToPage(new { id });
    }

    private async Task<bool> LoadAsync(int id)
    {
        Ticket = await db.Tickets.Include(t => t.Comments.OrderBy(c => c.CreatedAt)).FirstOrDefaultAsync(t => t.Id == id) ?? null!;
        return Ticket is not null;
    }

    private async Task LoadAgentsAsync() => Agents = await userManager.GetUsersInRoleAsync(RoleConstants.AgentRole);
    private bool CanManage() => User.IsInRole(RoleConstants.AdministratorRole) || User.IsInRole(RoleConstants.AgentRole) && Ticket.AssignedAgentId == userManager.GetUserId(User);
    private bool CanAccess() => User.IsInRole(RoleConstants.AdministratorRole) || Ticket.RequesterId == userManager.GetUserId(User) || Ticket.AssignedAgentId == userManager.GetUserId(User);
}
