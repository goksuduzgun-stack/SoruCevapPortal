using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortal.ViewModels;

public class AdminDashboardViewModel
{
    public int QuestionCount { get; set; }
    public int AnswerCount { get; set; }
    public int CategoryCount { get; set; }
    public int UserCount { get; set; }
    public int UnansweredCount { get; set; }
    public List<AdminRecentQuestionViewModel> RecentQuestions { get; set; } = new();
}

public class AdminRecentQuestionViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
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

public class AdminRoleItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int UserCount { get; set; }
}

public class AdminRoleManagementViewModel
{
    [Required(ErrorMessage = "Rol adı zorunludur.")]
    [StringLength(40, ErrorMessage = "Rol adı en fazla 40 karakter olabilir.")]
    [Display(Name = "Yeni Rol Adı")]
    public string NewRoleName { get; set; } = string.Empty;

    public List<AdminRoleItemViewModel> Roles { get; set; } = new();
}

public class AdminUserListItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class AdminUserRolesViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public List<RoleAssignmentItem> Roles { get; set; } = new();
}

public class RoleAssignmentItem
{
    public string RoleName { get; set; } = string.Empty;
    public bool Selected { get; set; }
}
