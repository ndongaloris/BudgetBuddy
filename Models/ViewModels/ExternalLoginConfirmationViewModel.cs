// File: Models/ViewModels/ExternalLoginConfirmationViewModel.cs
// ----------------------------------------------------------
// This ViewModel is used during external authentication flows
// (e.g., Google, Facebook, GitHub login).
//
// When a user signs in with an external provider for the first time,
// this ViewModel collects any additional required information
// (such as email or full name) that the provider might not supply.
// ----------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace BudgetBuddy.Models.ViewModels
{
    // The ExternalLoginConfirmationViewModel class defines the data
    // required to complete an external login process before creating
    // a local user account in the system.
    public class ExternalLoginConfirmationViewModel
    {
        // ----------------------------------------------------------
        // 🔹 Email Property
        // ----------------------------------------------------------
        // Stores the user's email address obtained from the external
        // authentication provider or entered manually if missing.
        //
        // The [Required] attribute ensures the user cannot proceed
        // without providing an email.
        // The [EmailAddress] attribute validates the format.
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        // ----------------------------------------------------------
        // 🔹 FullName Property
        // ----------------------------------------------------------
        // Captures the user's full name for profile creation.
        // This is required because not all external login providers
        // return a name by default.
        [Required(ErrorMessage = "Full name is required")]
        public string FullName { get; set; } = string.Empty;

        // ----------------------------------------------------------
        // 🔹 ProfileImageUrl Property
        // ----------------------------------------------------------
        // Optional property that stores the URL or path to the user's
        // profile image (if provided by the external provider).
        // Nullable (?) since some providers or users may not include it.
        public string? ProfileImageUrl { get; set; }
    }
}
