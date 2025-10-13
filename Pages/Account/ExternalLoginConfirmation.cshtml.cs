// ============================================================================
// File: Pages/Account/ExternalLoginConfirmation.cshtml.cs
// Description: Handles user confirmation and registration after authentication
//              with an external provider (e.g., Google, GitHub, Microsoft).
//              Validates incoming data, checks for existing accounts, creates
//              a new user if necessary, and securely links the external login.
// ============================================================================

using BudgetBuddy.Data;
using BudgetBuddy.Models;
using BudgetBuddy.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace BudgetBuddy.Pages.Account
{
    public class ExternalLoginConfirmationModel : PageModel
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly FinancyContext _context;
        private readonly ILogger<ExternalLoginConfirmationModel> _logger;

        // --------------------------------------------------------------------
        // Constructor: Injects Identity managers, EF context, and logger.
        // --------------------------------------------------------------------
        public ExternalLoginConfirmationModel(
            SignInManager<User> signInManager,
            UserManager<User> userManager,
            FinancyContext context,
            ILogger<ExternalLoginConfirmationModel> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
            _logger = logger;
        }

        // --------------------------------------------------------------------
        // Properties bound to the form on the confirmation page.
        // --------------------------------------------------------------------
        [BindProperty]
        public ExternalLoginConfirmationViewModel Input { get; set; } = new();

        // Return URL after successful login/registration.
        public string ReturnUrl { get; set; } = string.Empty;

        // Display name of the external provider (e.g., "Google", "GitHub").
        public string ProviderDisplayName { get; set; } = string.Empty;

        // User’s profile image URL from the provider (if available).
        public string ProfileImageUrl { get; set; } = string.Empty;

        // --------------------------------------------------------------------
        // GET: Loads external login info and pre-fills the form with claims data.
        // --------------------------------------------------------------------
        public async Task<IActionResult> OnGetAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/dashboard");

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                TempData["ErrorMessage"] = "Error loading external login information.";
                return RedirectToPage("./Login");
            }

            ProviderDisplayName = info.ProviderDisplayName ?? info.LoginProvider;

            // Extract email claim (most providers include this)
            Input.Email = info.Principal.FindFirstValue(ClaimTypes.Email) ?? string.Empty;

            // GitHub may use a custom claim for email
            if (string.IsNullOrEmpty(Input.Email) && info.LoginProvider == "GitHub")
                Input.Email = info.Principal.FindFirstValue("email") ?? string.Empty;

            // Extract full name (commonly under ClaimTypes.Name)
            Input.FullName = info.Principal.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

            // GitHub sometimes uses “login” for display name
            if (string.IsNullOrEmpty(Input.FullName) && info.LoginProvider == "GitHub")
                Input.FullName = info.Principal.FindFirstValue("login") ?? string.Empty;

            // Extract profile image (Google: picture | GitHub: avatar_url)
            Input.ProfileImageUrl = info.Principal.FindFirstValue("picture") ??
                                    info.Principal.FindFirstValue("avatar_url") ?? string.Empty;

            ProfileImageUrl = Input.ProfileImageUrl;

            _logger.LogInformation("External login confirmation for {Email} from {Provider}",
                Input.Email, info.LoginProvider);

            return Page();
        }

        // --------------------------------------------------------------------
        // POST: Handles the form submission to confirm or create the account.
        // --------------------------------------------------------------------
        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/dashboard");

            // If model validation fails, re-display the form.
            if (!ModelState.IsValid)
                return Page();

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                ModelState.AddModelError(string.Empty, "Error loading external login information during confirmation.");
                return Page();
            }

            // ================================================================
            // 1. VALIDATION: Check if email already exists
            // ================================================================
            var existingUser = await _userManager.FindByEmailAsync(Input.Email);
            if (existingUser != null)
            {
                // Check if this user already has the same provider linked
                var userLogins = await _userManager.GetLoginsAsync(existingUser);
                var hasThisLogin = userLogins.Any(l => l.LoginProvider == info.LoginProvider && l.ProviderKey == info.ProviderKey);

                if (hasThisLogin)
                {
                    // ✅ User already registered with this provider - sign them in
                    await _signInManager.SignInAsync(existingUser, false);
                    _logger.LogInformation("User {Email} signed in with existing {Provider} login", Input.Email, info.LoginProvider);
                    return LocalRedirect(returnUrl);
                }
                else
                {
                    // ❌ Email already associated with a different provider
                    ModelState.AddModelError(string.Empty,
                        $"The email address {Input.Email} is already associated with an existing account. " +
                        "Please sign in using your original authentication method or use a different email address.");
                    _logger.LogWarning("Registration blocked: Email {Email} already exists with different provider", Input.Email);
                    return Page();
                }
            }

            // ================================================================
            // 2. VALIDATION: Ensure username (email) is unique
            // ================================================================
            var existingUsername = await _userManager.FindByNameAsync(Input.Email);
            if (existingUsername != null)
            {
                ModelState.AddModelError(string.Empty,
                    $"The username {Input.Email} is already taken. Please use a different email address.");
                _logger.LogWarning("Registration blocked: Username {Email} already exists", Input.Email);
                return Page();
            }

            // ================================================================
            // 3. USER CREATION: Only proceed if all validations passed
            // ================================================================
            var user = new User
            {
                UserName = Input.Email,
                Email = Input.Email,
                FullName = Input.FullName.Trim(),
                ProfileInitials = GetInitials(Input.FullName),
                ProfileImageUrl = Input.ProfileImageUrl,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user);
            if (result.Succeeded)
            {
                // Link external provider login credentials
                var addLoginResult = await _userManager.AddLoginAsync(user, info);
                if (addLoginResult.Succeeded)
                {
                    // Create a default main account for the new user
                    _context.Accounts.Add(new BudgetBuddy.Models.Account
                    {
                        Name = "Main Account",
                        Type = "Checking",
                        Balance = 0,
                        UserId = user.Id
                    });

                    await _context.SaveChangesAsync();

                    // Sign the user in and redirect
                    await _signInManager.SignInAsync(user, false);
                    _logger.LogInformation("New external user {Email} created with {Provider}", Input.Email, info.LoginProvider);
                    return LocalRedirect(returnUrl);
                }
                else
                {
                    // If linking external login fails, rollback user creation
                    await _userManager.DeleteAsync(user);
                    foreach (var error in addLoginResult.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
                    return Page();
                }
            }

            // Display identity creation errors if any
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return Page();
        }

        // --------------------------------------------------------------------
        // Helper: Generates user initials from full name (e.g., “John Doe” → “JD”)
        // --------------------------------------------------------------------
        private string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "U";

            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length == 1
                ? parts[0][0].ToString().ToUpper()
                : (parts[0][0].ToString() + parts[^1][0].ToString()).ToUpper();
        }
    }
}
