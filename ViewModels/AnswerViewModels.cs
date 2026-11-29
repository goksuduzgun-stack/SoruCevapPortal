using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SoruCevapPortal.ViewModels;

/// <summary>
/// Yönetici panelindeki cevap listesinde her satırı temsil eder.
/// </summary>
public class AnswerListItemViewModel
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public int QuestionId { get; set; }
    public string QuestionTitle { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Cevap ekleme formunda kullanılan ViewModel.
/// </summary>
public class AnswerFormViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Bir soru seçin.")]
    [Display(Name = "Soru")]
    public int QuestionId { get; set; }

    [Required(ErrorMessage = "Cevap içeriği zorunludur.")]
    [StringLength(4000, ErrorMessage = "Cevap en fazla 4000 karakter olabilir.")]
    [Display(Name = "Cevap")]
    public string Content { get; set; } = string.Empty;

    public IEnumerable<SelectListItem> Questions { get; set; } = Enumerable.Empty<SelectListItem>();
}

/// <summary>
/// Cevap yönetimi sayfasının tamamı: soru filtresi, cevap listesi ve cevap ekleme formu.
/// </summary>
public class AnswerManagementViewModel
{
    public int? QuestionId { get; set; }
    public List<AnswerListItemViewModel> Answers { get; set; } = new();
    public AnswerFormViewModel NewAnswer { get; set; } = new();
}
