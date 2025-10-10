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
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly FinancyContext _context;
        private readonly ILogger<DeleteAccountModel> _logger;
        private readonly AccountDeletionService _accountDeletionService;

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

        [BindProperty]
        public string ConfirmationText { get; set; } = string.Empty;

        [BindProperty]
        public bool IsConfirmed { get; set; } = false;

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            _logger.LogInformation("Delete account page loaded for user {UserId}", _userManager.GetUserId(User));
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToPage("/Account/Login");
            }

            // If we're not confirmed yet, check the confirmation text
            if (!IsConfirmed)
            {
                if (ConfirmationText?.ToUpper() != "DELETE MY ACCOUNT")
                {
                    ErrorMessage = "Please type 'DELETE MY ACCOUNT' exactly as shown to confirm.";
                    return Page();
                }

                // Set confirmed and return to show the final confirmation
                IsConfirmed = true;
                _logger.LogInformation("User {UserId} confirmed account deletion", user.Id);
                return Page();
            }
            else
            {
                // This is the final deletion step
                _logger.LogInformation("Starting final account deletion for user {UserId}", user.Id);

                try
                {
                    // Use the account deletion service
                    var result = await _accountDeletionService.DeleteUserAccountAsync(user.Id);

                    if (result)
                    {
                        _logger.LogInformation("Account successfully deleted for user {UserId}", user.Id);
                        
                        // Sign out the user
                        await _signInManager.SignOutAsync();
                        
                        // Clear the authentication cookie manually
                        Response.Cookies.Delete(".AspNetCore.Identity.Application");
                        
                        // Redirect to success page
                        return RedirectToPage("/Account/DeleteSuccess");
                    }
                    else
                    {
                        ErrorMessage = "Failed to delete account. Please try again or contact support.";
                        _logger.LogError("Failed to delete account for user {UserId}", user.Id);
                        IsConfirmed = false; // Reset to initial state
                        return Page();
                    }
                }
                catch (Exception ex)
                {
                    ErrorMessage = "An error occurred while deleting your account. Please try again.";
                    _logger.LogError(ex, "Exception occurred while deleting account for user {UserId}", user.Id);
                    IsConfirmed = false; // Reset to initial state
                    return Page();
                }
            }
        }
    }
}