using System.ComponentModel.DataAnnotations;

namespace NewsPortal.Api.Models;

public class Comment
{
    public int Id { get; set; }
    
    [Required]
    public string Text { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public int ArticleId { get; set; }
    public Article? Article { get; set; }
    
    public int UserId { get; set; }
    public User? User { get; set; }
}