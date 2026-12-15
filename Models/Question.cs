using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortal.Models;

public class Question
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Soru başlığı zorunludur.")]
    [StringLength(200, ErrorMessage = "Soru başlığı en fazla 200 karakter olabilir.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soru içeriği zorunludur.")]
    [StringLength(4000, ErrorMessage = "Soru içeriği en fazla 4000 karakter olabilir.")]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ViewCount { get; set; }

    [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public string? UserId { get; set; }
    public AppUser? User { get; set; }

    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}
