using HealthTrack_UnderstandingMVC_UI.Models;

namespace HealthTrack_UnderstandingMVC_UI.Services.Interface;

/// <summary>
/// Service for validating various token types used in the application
/// </summary>
public interface ITokenValidationService
{
    /// <summary>
    /// Validates an email confirmation token for a specific user
    /// </summary>
    /// <param name="user">The user associated with the token</param>
    /// <param name="token">The token to validate (should be base64url encoded)</param>
    /// <returns>True if token is valid and can be used for email confirmation; otherwise false</returns>
    Task<bool> ValidateEmailConfirmationTokenAsync(AppUser user, string token);

    /// <summary>
    /// Validates a password reset token for a specific user
    /// </summary>
    /// <param name="user">The user associated with the token</param>
    /// <param name="token">The token to validate (should be base64url encoded)</param>
    /// <returns>True if token is valid and can be used for password reset; otherwise false</returns>
    Task<bool> ValidatePasswordResetTokenAsync(AppUser user, string token);

    /// <summary>
    /// Checks if a token string is in a valid format
    /// </summary>
    /// <param name="token">The token to validate</param>
    /// <returns>True if token format is valid; otherwise false</returns>
    bool IsTokenFormatValid(string token);

    /// <summary>
    /// Checks if a token is null, empty, or whitespace
    /// </summary>
    /// <param name="token">The token to check</param>
    /// <returns>True if token is valid; false if null, empty, or whitespace</returns>
    bool IsTokenNullOrEmpty(string token);
}
