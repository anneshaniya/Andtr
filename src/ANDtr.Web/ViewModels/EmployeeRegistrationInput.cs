using System.ComponentModel.DataAnnotations;

namespace ANDtr.Web.ViewModels;

public class EmployeeRegistrationInput : CustomerRegistrationInput
{
    [Required, StringLength(120), Display(Name = "Full name")]
    public string DisplayName { get; set; } = "";
}
