// File: Pages/Account/DeleteAccount.cshtml.cs
// ----------------------------------------------------------------------
// This Razor Page Model handles the account deletion workflow in the
// BudgetBuddy application.
//
// It ensures users explicitly confirm deletion, securely removes all
// associated data, and signs them out once the operation completes.
//
// Dependencies used:
//   - UserManager<User> and SignInManager<User> (Identity)
//   - FinancyContext (Database access)
//   - ILogger<DeleteAccountModel> (Logging)
//   - AccountDeletionService (Encapsulates deletion logic)
// ----------------------------------------------------------------------

using BudgetBuddy.Data;
using BudgetBuddy.Models;
using BudgetBuddy.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BudgetBuddy.Pages.Account
{
    public class DeleteAccountModel : PageModel
    {
        // -------------------------------
        // 🔹 Injected Dependencies
        // -------------------------------
        private readonly UserManager<User> _userManager; // For managing user data and identity operations
        private readonly SignInManager<User> _signInManager; // For handling sign-in and sign-out
        private readonly FinancyContext _context; // Application database context
        private readonly ILogger<DeleteAccountModel> _logger; // For structured logging
        private readonly AccountDeletionService _accountDeletionService; // Custom service that encapsulates account cleanup logic

        // -------------------------------
        // 🔹 Constructor Injection
        // -------------------------------
        public DeleteAccountModel(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            FinancyContext context,
            ILogger<DeleteAccountModel> logger,
            AccountDeletionService accountDeletionService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _logger = logger;
            _accountDeletionService = accountDeletionService;
        }

        // -------------------------------
        // 🔹 Bound Properties
        // -------------------------------

        // User input for confirmation text.
        // The user must type “DELETE MY ACCOUNT” to confirm.
        [BindProperty]
        public string ConfirmationText { get; set; } = string.Empty;

        // Indicates whether the user has completed the initial confirmation.
        [BindProperty]
        public bool IsConfirmed { get; set; } = false;

        // Displays error messages or feedback on the page.
        public string ErrorMessage { get; set; } = string.Empty;

        // -------------------------------
        // 🔹 GET: Display Delete Page
        // -------------------------------
        public void OnGet()
        {
            _logger.LogInformation("Delete account page loaded for user {UserId}", _userManager.GetUserId(User));
        }

        // -------------------------------
        // 🔹 POST: Handle Delete Request
        // -------------------------------
        public async Task<IActionResult> OnPostAsync()
        {
            // Retrieve the current authenticated user
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                // If user is not found (possibly session expired), redirect to login
                return RedirectToPage("/Account/Login");
            }

            // --------------------------------------------------
            // Step 1: Validate confirmation phrase
            // --------------------------------------------------
            if (!IsConfirmed)
            {
                if (ConfirmationText?.ToUpper() != "DELETE MY ACCOUNT")
                {
                    ErrorMessage = "Please type 'DELETE MY ACCOUNT' exactly as shown to confirm.";
                    return Page();
                }

                // Mark as confirmed, show final confirmation prompt
                IsConfirmed = true;
                _logger.LogInformation("User {UserId} confirmed account deletion", user.Id);
                return Page();
            }

            // --------------------------------------------------
            // Step 2: Proceed with final deletion
            // --------------------------------------------------
            _logger.LogInformation("Starting final account deletion for user {UserId}", user.Id);

            try
            {
                // Delegate deletion to the service handling related data cleanup
                var result = await _accountDeletionService.DeleteUserAccountAsync(user.Id);

                if (result)
                {
                    // Successful deletion
                    _logger.LogInformation("Account successfully deleted for user {UserId}", user.Id);

                    // Sign out to invalidate session
                    await _signInManager.SignOutAsync();

                    // Remove authentication cookie manually for safety
                    Response.Cookies.Delete(".AspNetCore.Identity.Application");

                    // Redirect to confirmation/success page
                    return RedirectToPage("/Account/DeleteSuccess");
                }
                else
                {
                    // If the deletion service failed for some reason
                    ErrorMessage = "Failed to delete account. Please try again or contact support.";
                    _logger.LogError("Failed to delete account for user {UserId}", user.Id);
                    IsConfirmed = false;
                    return Page();
                }
            }
            catch (Exception ex)
            {
                // Handle unexpected errors gracefully
                ErrorMessage = "An error occurred while deleting your account. Please try again.";
                _logger.LogError(ex, "Exception occurred while deleting account for user {UserId}", user.Id);
                IsConfirmed = false;
                return Page();
            }
        }
    }
}
