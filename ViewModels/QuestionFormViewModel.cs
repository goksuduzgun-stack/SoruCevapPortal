using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SoruCevapPortal.ViewModels;

/// <summary>
/// Soru ekleme ve güncelleme formlarında kullanılan ViewModel.
/// Veritabanı modeli (Question) doğrudan view'a gönderilmez.
/// </summary>
public class QuestionFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Soru başlığı zorunludur.")]
    [StringLength(200, ErrorMessage = "Soru başlığı en fazla 200 karakter olabilir.")]
    [Display(Name = "Soru başlığı")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soru içeriği zorunludur.")]
    [StringLength(4000, ErrorMessage = "Soru içeriği en fazla 4000 karakter olabilir.")]
    [Display(Name = "Soru içeriği")]
    public string Content { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Bir kategori seçin.")]
    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }

    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
}
