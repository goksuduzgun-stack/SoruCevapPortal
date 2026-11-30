using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortal.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, StringLength(100), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "User";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
