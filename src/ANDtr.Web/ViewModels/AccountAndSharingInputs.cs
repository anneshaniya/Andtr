using System.ComponentModel.DataAnnotations;
namespace ANDtr.Web.ViewModels;
public class LoginInput
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
    [RegularExpression("^(Employee|Customer)$")] public string? AccountType { get; set; }
}
public class CustomerRegistrationInput
{
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = "";
    [Required, StringLength(128, MinimumLength = 12), DataType(DataType.Password)]
    public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm password")] public string ConfirmPassword { get; set; } = "";
}
public class ShareInput
{
    public int ReviewId { get; set; }
    [Required] public string CustomerId { get; set; } = "";
    [MinLength(1), MaxLength(100)] public int[] SelectedIds { get; set; } = [];
    public bool IncludeAllComments { get; set; } = true;
    [MaxLength(100)] public int[] CommentIds { get; set; } = [];
}
public class CommentInput
{
    [Required, StringLength(4000)] public string Body { get; set; } = "";
    public int? SharedNoticeId { get; set; }
}
