using System.ComponentModel.DataAnnotations;

namespace HealthTrack_UnderstandingMVC_UI.ViewModels;

public class ResendConfirmationEmailViewModel
{
    [Required(ErrorMessage = "Email Id is Required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string Email { get; set; } = null!;
}
