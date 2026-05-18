using System.ComponentModel.DataAnnotations;

namespace NewsPortal.Api.Models;

public class User
{
    public int Id { get; set; }
    
    [Required]
    public string UserName { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string Password { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}