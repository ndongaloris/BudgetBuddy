// ================================================================
// File: Pages/Account/ExternalLogin.cshtml.cs
// Description: Initiates and handles callback for external provider login
// ================================================================

using BudgetBuddy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetBuddy.Pages.Account
{
    public class ExternalLoginModel : PageModel
    {
        // Injected dependencies for sign-in management and logging
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<ExternalLoginModel> _logger;

        // Constructor initializes SignInManager and Logger
        public ExternalLoginModel(SignInManager<User> signInManager, ILogger<ExternalLoginModel> logger)
        {
            _signInManager = signInManager;
            _logger = logger;
        }

        // ------------------------------------------------------------
        // Handles the initial request to start external authentication
        // ------------------------------------------------------------
        public IActionResult OnGet(string provider, string returnUrl = null)
        {
            // Log which provider is being used (e.g., GitHub, Google)
            _logger.LogInformation("Starting external login with {Provider}", provider);

            // Define callback URL after external authentication completes
            var redirectUrl = Url.Page("./ExternalLogin", pageHandler: "Callback", values: new { returnUrl });

            // Configure authentication properties for the chosen provider
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);

            // Challenge the specified provider (redirects user to provider’s login page)
            return new ChallengeResult(provider, properties);
        }

        // -------------------------------------------------------------------
        // Handles the callback after the external provider authenticates user
        // -------------------------------------------------------------------
        public async Task<IActionResult> OnGetCallbackAsync(string returnUrl = null, string remoteError = null)
        {
            // Default redirect path after successful login
            returnUrl ??= Url.Content("~/dashboard");

            // Handle errors returned from the external provider
            if (remoteError != null)
            {
                _logger.LogError("External login error: {Error}", remoteError);
                TempData["ErrorMessage"] = $"Error from external provider: {remoteError}";
                return RedirectToPage("./Login");
            }

            // Retrieve external login information (contains provider details)
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                _logger.LogError("External login info is null");
                TempData["ErrorMessage"] = "Error loading external login information.";
                return RedirectToPage("./Login");
            }

            // Attempt to sign in the user using the external login credentials
            var result = await _signInManager.ExternalLoginSignInAsync(
                info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);

            // If sign-in succeeds, update tokens and redirect to the dashboard
            if (result.Succeeded)
            {
                _logger.LogInformation("User logged in via {Provider}", info.LoginProvider);
                await _signInManager.UpdateExternalAuthenticationTokensAsync(info); // Refresh tokens
                return LocalRedirect(returnUrl);
            }

            // If user account is locked, redirect to lockout page
            if (result.IsLockedOut)
            {
                _logger.LogWarning("User account locked out during external login");
                return RedirectToPage("./Lockout");
            }

            // If user does not exist, redirect to external login confirmation page
            _logger.LogInformation("New external user detected — redirecting to confirmation page");
            return RedirectToPage("/Account/ExternalLoginConfirmation", new { ReturnUrl = returnUrl });
        }
    }
}
