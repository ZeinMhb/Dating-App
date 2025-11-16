using System.ComponentModel.DataAnnotations;

namespace API.Models;

public class Like
{
    public int Id { get; set; }
    
    [Required]
    public string SourceUserId { get; set; } = string.Empty;
    
    [Required]
    public string TargetUserId { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public virtual ApplicationUser SourceUser { get; set; } = null!;
    public virtual ApplicationUser TargetUser { get; set; } = null!;
}