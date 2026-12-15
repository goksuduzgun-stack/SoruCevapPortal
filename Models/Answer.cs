using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortal.Models;

public class Answer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Cevap içeriği zorunludur.")]
    [StringLength(4000, ErrorMessage = "Cevap en fazla 4000 karakter olabilir.")]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsAccepted { get; set; }

    [Required]
    public int QuestionId { get; set; }
    public Question? Question { get; set; }

    public string? UserId { get; set; }
    public AppUser? User { get; set; }
}
