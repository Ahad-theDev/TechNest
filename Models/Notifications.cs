using System.ComponentModel.DataAnnotations;

namespace TechNest.Models;

public class Notification
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Message { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsRead { get; set; }
}