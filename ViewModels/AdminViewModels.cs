using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortal.ViewModels;

public class AdminDashboardViewModel
{
    public int QuestionCount { get; set; }
    public int AnswerCount { get; set; }
    public int CategoryCount { get; set; }
    public int UnansweredCount { get; set; }
    public List<AdminRecentQuestionViewModel> RecentQuestions { get; set; } = new();
}

public class AdminRecentQuestionViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int AnswerCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminCategoryItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int QuestionCount { get; set; }
}

public class AdminCategoryManagementViewModel
{
    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(80, ErrorMessage = "Kategori adı en fazla 80 karakter olabilir.")]
    [Display(Name = "Kategori adı")]
    public string NewCategoryName { get; set; } = string.Empty;

    public List<AdminCategoryItemViewModel> Categories { get; set; } = new();
}
