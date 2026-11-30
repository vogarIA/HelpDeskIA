using System.ComponentModel.DataAnnotations;

namespace helpdesk.Models;

public class AppNotification
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = string.Empty;
    public int TicketId { get; set; }
    [Required, StringLength(500)] public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
