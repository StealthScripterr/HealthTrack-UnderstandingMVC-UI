using HealthTrack_UnderstandingMVC_UI.Models;
using HealthTrack_UnderstandingMVC_UI.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace HealthTrack_UnderstandingMVC_UI.Services.Interface;

public interface IAccountService
{
    Task<IdentityResult> RegisterUserAsync(RegisterViewModel model);
    Task<IdentityResult> ConfirmEmailAsync(Guid userId, string token);
    Task<SignInResult> LoginUserAsync(LoginViewModel model);
    Task LogoutUserAsync();
    Task SendEmailConfirmationAsync(string email);
    Task<ProfileViewModel> GetUserProfileByEmailAsync(string email);
}
