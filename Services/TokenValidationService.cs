using HealthTrack_UnderstandingMVC_UI.Models;
using HealthTrack_UnderstandingMVC_UI.Services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace HealthTrack_UnderstandingMVC_UI.Services
{
    /// <summary>
    /// Service for validating tokens used in the application
    /// Handles validation of email confirmation tokens, password reset tokens, and token format checks
    /// </summary>
    public class TokenValidationService : ITokenValidationService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<TokenValidationService> _logger;

        public TokenValidationService(UserManager<AppUser> userManager, ILogger<TokenValidationService> logger)
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Validates an email confirmation token for a specific user
        /// </summary>
        public async Task<bool> ValidateEmailConfirmationTokenAsync(AppUser user, string token)
        {
            try
            {
                // Check for null or empty user
                if (user == null)
                {
                    _logger.LogWarning("Email confirmation token validation failed: User is null");
                    return false;
                }

                // Check for null, empty, or whitespace token
                if (IsTokenNullOrEmpty(token))
                {
                    _logger.LogWarning("Email confirmation token validation failed for user {UserId}: Token is null or empty", user.Id);
                    return false;
                }

                // Check token format
                if (!IsTokenFormatValid(token))
                {
                    _logger.LogWarning("Email confirmation token validation failed for user {UserId}: Invalid token format", user.Id);
                    return false;
                }

                // Decode the base64url encoded token
                try
                {
                    var decodedBytes = WebEncoders.Base64UrlDecode(token);
                    var decodedToken = Encoding.UTF8.GetString(decodedBytes);

                    // Verify the token using Identity's token validation
                    // VerifyUserTokenAsync returns true if token is valid, false otherwise
                    var isValid = await _userManager.VerifyUserTokenAsync(user, TokenOptions.DefaultEmailProvider, "EmailConfirmation", decodedToken);

                    if (!isValid)
                    {
                        _logger.LogWarning("Email confirmation token validation failed for user {UserId}: Token verification failed", user.Id);
                    }
                    else
                    {
                        _logger.LogInformation("Email confirmation token validation succeeded for user {UserId}", user.Id);
                    }

                    return isValid;
                }
                catch (FormatException ex)
                {
                    _logger.LogWarning(ex, "Email confirmation token validation failed for user {UserId}: Base64 decode error", user.Id);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during email confirmation token validation for user {UserId}", user?.Id);
                return false;
            }
        }

        /// <summary>
        /// Validates a password reset token for a specific user
        /// </summary>
        public async Task<bool> ValidatePasswordResetTokenAsync(AppUser user, string token)
        {
            try
            {
                // Check for null or empty user
                if (user == null)
                {
                    _logger.LogWarning("Password reset token validation failed: User is null");
                    return false;
                }

                // Check for null, empty, or whitespace token
                if (IsTokenNullOrEmpty(token))
                {
                    _logger.LogWarning("Password reset token validation failed for user {UserId}: Token is null or empty", user.Id);
                    return false;
                }

                // Check token format
                if (!IsTokenFormatValid(token))
                {
                    _logger.LogWarning("Password reset token validation failed for user {UserId}: Invalid token format", user.Id);
                    return false;
                }

                // Decode the base64url encoded token
                try
                {
                    var decodedBytes = WebEncoders.Base64UrlDecode(token);
                    var decodedToken = Encoding.UTF8.GetString(decodedBytes);

                    // Verify the token using Identity's token validation
                    var isValid = await _userManager.VerifyUserTokenAsync(user, TokenOptions.DefaultProvider, "ResetPassword", decodedToken);

                    if (!isValid)
                    {
                        _logger.LogWarning("Password reset token validation failed for user {UserId}: Token verification failed", user.Id);
                    }
                    else
                    {
                        _logger.LogInformation("Password reset token validation succeeded for user {UserId}", user.Id);
                    }

                    return isValid;
                }
                catch (FormatException ex)
                {
                    _logger.LogWarning(ex, "Password reset token validation failed for user {UserId}: Base64 decode error", user.Id);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during password reset token validation for user {UserId}", user?.Id);
                return false;
            }
        }

        /// <summary>
        /// Checks if a token string is in a valid format
        /// Validates that the token is a proper base64url encoded string
        /// </summary>
        public bool IsTokenFormatValid(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return false;

            try
            {
                // Attempt to decode the token as base64url
                // If this succeeds without exception, format is valid
                var decodedBytes = WebEncoders.Base64UrlDecode(token);

                // Ensure the decoded result is not empty
                return decodedBytes.Length > 0;
            }
            catch (FormatException)
            {
                // Token is not valid base64url format
                return false;
            }
            catch (Exception)
            {
                // Any other exception indicates invalid format
                return false;
            }
        }

        /// <summary>
        /// Checks if a token is null, empty, or whitespace
        /// </summary>
        public bool IsTokenNullOrEmpty(string token)
        {
            return string.IsNullOrWhiteSpace(token);
        }
    }
}
