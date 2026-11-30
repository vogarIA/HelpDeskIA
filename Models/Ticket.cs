using System.ComponentModel.DataAnnotations;

namespace helpdesk.Models;

public class Ticket
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    public TicketStatus Status { get; set; } = TicketStatus.Abierto;

    public TicketPriority Priority { get; set; } = TicketPriority.D;

    [Required]
    public string RequesterId { get; set; } = string.Empty;

    public string? AssignedAgentId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
}
