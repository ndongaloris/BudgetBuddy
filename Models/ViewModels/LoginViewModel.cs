// File: BudgetBuddy/Models/ViewModels/LoginViewModel.cs

using System.ComponentModel.DataAnnotations;

namespace BudgetBuddy.Models.ViewModels
{
    /// <summary>
    /// ViewModel for user authentication (login) in the BudgetBuddy application.
    /// This class captures user credentials and provides validation for the login process.
    /// Used by the authentication system to verify user identity and grant access to the application.
    /// </summary>
    public class LoginViewModel
    {
        /// <summary>
        /// Gets or sets the user's email address used for authentication.
        /// Required field with both required validation and email format validation.
        /// Serves as the username for the application login.
        /// </summary>
        [Required(ErrorMessage = "Email is required")] // Validation: Field must not be empty
        [EmailAddress(ErrorMessage = "Invalid email address")] // Validation: Must be in valid email format
        public string Email { get; set; } = string.Empty; // Initialize with empty string

        /// <summary>
        /// Gets or sets the user's password for authentication.
        /// Required field that must be provided to verify user identity.
        /// The password is hashed and compared against the stored hash in the database.
        /// </summary>
        [Required(ErrorMessage = "Password is required")] // Validation: Field must not be empty
        public string Password { get; set; } = string.Empty; // Initialize with empty string

        /// <summary>
        /// Gets or sets a value indicating whether the login should be persisted across browser sessions.
        /// When true, the authentication cookie will be stored as a persistent cookie.
        /// When false, the authentication cookie will be a session cookie (expires when browser closes).
        /// </summary>
        public bool RememberMe { get; set; } // Optional: Controls persistent login
    }
}