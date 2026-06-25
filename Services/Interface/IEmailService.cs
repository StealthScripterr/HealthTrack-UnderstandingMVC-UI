namespace HealthTrack_UnderstandingMVC_UI.Services.Interface;

public interface IEmailService
{
    Task SendRegistrationConfirmationEmailAsync(string toEmail, string firstName, string confirmationLink);
    Task SendAccountCreatedEmailAsync(string toEmail, string firstName, string loginLink);
    Task SendResendConfirmationEmailAsync(string toEmail, string firstName, string confirmationLink);
}
