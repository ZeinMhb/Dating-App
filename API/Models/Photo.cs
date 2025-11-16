using System.ComponentModel.DataAnnotations;

namespace API.Models;

public class Photo
{
    public int Id { get; set; }
    
    [Required]
    public string Url { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    public DateTime DateAdded { get; set; } = DateTime.UtcNow;
    public bool IsMain { get; set; } = false;
    
    [Required]
    public string UserId { get; set; } = string.Empty;
    public virtual ApplicationUser User { get; set; } = null!;
}