using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SoruCevapPortal.Models;

public class AppUser : IdentityUser
{
    [Required, StringLength(60)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Bio { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}
