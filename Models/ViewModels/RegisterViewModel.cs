// File: Models/ViewModels/RegisterViewModel.cs
// ----------------------------------------------------------
// This ViewModel defines the structure and validation rules
// for user registration input in the BudgetBuddy application.
//
// It collects and validates data provided by a user during
// the registration process before creating a new User record
// in the database through the controller.
// ----------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace BudgetBuddy.Models.ViewModels
{
    // The RegisterViewModel acts as a data carrier between
    // the registration form in the view and the controller logic.
    // It includes validation attributes to ensure users provide
    // valid and consistent information before account creation.
    public class RegisterViewModel
    {
        // ----------------------------------------------------------
        // 🔹 FullName Property
        // ----------------------------------------------------------
        // The user's complete name (e.g., "Jane Doe").
        // This field is required for personalized greetings
        // and user identification throughout the application.
        [Required(ErrorMessage = "Full name is required")]
        public string FullName { get; set; } = string.Empty;

        // ----------------------------------------------------------
        // 🔹 Email Property
        // ----------------------------------------------------------
        // The email address used as a unique identifier for login.
        // Includes built-in validation to ensure the format is correct.
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        // ----------------------------------------------------------
        // 🔹 Password Property
        // ----------------------------------------------------------
        // The user's chosen password for authentication.
        // Required field with a length constraint to improve security.
        // The minimum length is set to 6, but can be adjusted as needed.
        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, ErrorMessage = "Password must be at least {2} and max {1} characters long", MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        // ----------------------------------------------------------
        // 🔹 ConfirmPassword Property
        // ----------------------------------------------------------
        // Ensures that the user retypes their password correctly.
        // The [Compare] attribute checks that this matches
        // the Password property value to prevent typos.
        [Required(ErrorMessage = "Please confirm your password")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
