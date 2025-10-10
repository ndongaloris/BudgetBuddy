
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
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<ExternalLoginModel> _logger;

        public ExternalLoginModel(SignInManager<User> signInManager, ILogger<ExternalLoginModel> logger)
        {
            _signInManager = signInManager;
            _logger = logger;
        }

        public IActionResult OnGet(string provider, string returnUrl = null)
        {
            _logger.LogInformation("Starting external login with {Provider}", provider);

            var redirectUrl = Url.Page("./ExternalLogin", pageHandler: "Callback", values: new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);

            return new ChallengeResult(provider, properties);
        }

        public async Task<IActionResult> OnGetCallbackAsync(string returnUrl = null, string remoteError = null)
        {
            returnUrl ??= Url.Content("~/dashboard");

            if (remoteError != null)
            {
                _logger.LogError("External login error: {Error}", remoteError);
                TempData["ErrorMessage"] = $"Error from external provider: {remoteError}";
                return RedirectToPage("./Login");
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                _logger.LogError("External login info is null");
                TempData["ErrorMessage"] = "Error loading external login information.";
                return RedirectToPage("./Login");
            }

            var result = await _signInManager.ExternalLoginSignInAsync(
                info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);

            if (result.Succeeded)
            {
                _logger.LogInformation("User logged in via {Provider}", info.LoginProvider);
                await _signInManager.UpdateExternalAuthenticationTokensAsync(info); // Add await here
                return LocalRedirect(returnUrl);
            }

            if (result.IsLockedOut)
            {
                _logger.LogWarning("User account locked out during external login");
                return RedirectToPage("./Lockout");
            }

            // If no existing account, redirect to confirmation page
            _logger.LogInformation("New external user detected — redirecting to confirmation page");
            return RedirectToPage("/Account/ExternalLoginConfirmation", new { ReturnUrl = returnUrl });

        }
    }
}
