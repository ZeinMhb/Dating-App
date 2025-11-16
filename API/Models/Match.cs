using System.ComponentModel.DataAnnotations;

namespace API.Models;

public class Match
{
    public int Id { get; set; }
    
    [Required]
    public string User1Id { get; set; } = string.Empty;
    
    [Required]
    public string User2Id { get; set; } = string.Empty;
    
    public DateTime MatchedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    
    public virtual ApplicationUser User1 { get; set; } = null!;
    public virtual ApplicationUser User2 { get; set; } = null!;
    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}