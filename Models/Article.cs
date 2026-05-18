using System.ComponentModel.DataAnnotations;

namespace NewsPortal.Api.Models;

public class Article
{
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    public string Content { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public int UserId { get; set; }
    public User? User { get; set; }
}