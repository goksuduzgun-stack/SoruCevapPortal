using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortal.ViewModels;

public class QuestionSummaryViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Excerpt { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorInitials { get; set; } = "?";
    public int AnswerCount { get; set; }
    public int ViewCount { get; set; }
    public bool HasAcceptedAnswer { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CategoryLinkViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int QuestionCount { get; set; }
}

public class HomeIndexViewModel
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string Sort { get; set; } = "latest";
    public int TotalQuestionCount { get; set; }
    public int TotalAnswerCount { get; set; }
    public List<CategoryLinkViewModel> Categories { get; set; } = new();
    public List<QuestionSummaryViewModel> Questions { get; set; } = new();
}

public class QuestionDetailViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorInitials { get; set; } = "?";
    public string? AuthorId { get; set; }
    public int ViewCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool CanManageQuestion { get; set; }
    public List<AnswerItemViewModel> Answers { get; set; } = new();

    [Required(ErrorMessage = "Cevap içeriği zorunludur.")]
    [StringLength(4000, ErrorMessage = "Cevap en fazla 4000 karakter olabilir.")]
    [Display(Name = "Cevabınız")]
    public string NewAnswerContent { get; set; } = string.Empty;
}

public class AnswerItemViewModel
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorInitials { get; set; } = "?";
    public bool IsAccepted { get; set; }
    public DateTime CreatedAt { get; set; }
}
