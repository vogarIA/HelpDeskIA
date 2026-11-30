using System.ComponentModel.DataAnnotations;

namespace helpdesk.Models;

public class TicketComment
{
    public int Id { get; set; }
    public int TicketId { get; set; }

    [Required]
    public string AuthorId { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Ticket Ticket { get; set; } = null!;
}
