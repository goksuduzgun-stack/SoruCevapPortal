namespace SoruCevapPortal.ViewModels;

/// <summary>Ana sayfadaki soru kartı.</summary>
public class QuestionSummaryViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Excerpt { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int AnswerCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>Sol menüdeki kategori bağlantısı.</summary>
public class CategoryLinkViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int QuestionCount { get; set; }
}

/// <summary>Herkese açık ana sayfa.</summary>
public class HomeIndexViewModel
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public int TotalQuestionCount { get; set; }
    public List<CategoryLinkViewModel> Categories { get; set; } = new();
    public List<QuestionSummaryViewModel> Questions { get; set; } = new();
}

/// <summary>Herkese açık soru detay sayfası.</summary>
public class QuestionDetailViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<AnswerItemViewModel> Answers { get; set; } = new();
}

public class AnswerItemViewModel
{
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
