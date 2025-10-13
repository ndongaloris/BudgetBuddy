// File: Services/AccountDeletionService.cs

// Import necessary namespaces for data access, models, authentication, and logging
using BudgetBuddy.Data;
using BudgetBuddy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BudgetBuddy.Services
{
    /// <summary>
    /// Service responsible for handling user account deletion and associated data cleanup
    /// Implements secure and transactional deletion of user data to maintain database integrity
    /// </summary>
    public class AccountDeletionService
    {
        // Database context for accessing application data
        private readonly FinancyContext _context;
        
        // User manager for handling ASP.NET Core Identity user operations
        private readonly UserManager<User> _userManager;
        
        // Logger for tracking deletion operations and debugging
        private readonly ILogger<AccountDeletionService> _logger;

        /// <summary>
        /// Constructor for dependency injection
        /// </summary>
        /// <param name="context">Database context for financial data</param>
        /// <param name="userManager">User management service for Identity operations</param>
        /// <param name="logger">Logging service for operation tracking</param>
        public AccountDeletionService(
            FinancyContext context,
            UserManager<User> userManager,
            ILogger<AccountDeletionService> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // In AccountDeletionService.cs - Update the method to find user properly

        /// <summary>
        /// Main method to delete a user account and all associated data
        /// Performs deletion in a transactional manner to ensure data consistency
        /// </summary>
        /// <param name="userId">The unique identifier of the user to delete</param>
        /// <returns>True if deletion was successful, false if failed</returns>
        public async Task<bool> DeleteUserAccountAsync(string userId)
        {
            // Begin database transaction to ensure atomic operation
            // If any step fails, all changes will be rolled back
            await using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                // Log the start of deletion process for auditing
                _logger.LogInformation("Starting account deletion for user {UserId}", userId);

                // Find user by ID - this should work
                // Uses Identity framework to locate the user
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    // User not found - log warning and return failure
                    _logger.LogWarning("User {UserId} not found for deletion", userId);
                    return false;
                }

                // Log successful user lookup for tracking
                _logger.LogInformation("Found user {Email} for deletion", user.Email);

                // 1. Delete user's transactions
                // Retrieve all transactions associated with the user
                var transactions = await _context.Transactions
                    .Where(t => t.UserId == userId)
                    .ToListAsync();
                
                // Check if user has any transactions to delete
                if (transactions.Any())
                {
                    // Remove all transactions in bulk for efficiency
                    _context.Transactions.RemoveRange(transactions);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Deleted {Count} transactions for user {UserId}", transactions.Count, userId);
                }

                // 2. Delete user's accounts
                // Retrieve all financial accounts associated with the user
                var accounts = await _context.Accounts
                    .Where(a => a.UserId == userId)
                    .ToListAsync();
                
                // Check if user has any accounts to delete
                if (accounts.Any())
                {
                    // Remove all accounts in bulk
                    _context.Accounts.RemoveRange(accounts);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Deleted {Count} accounts for user {UserId}", accounts.Count, userId);
                }

                // 3. Delete user's external logins (if any)
                // Handle OAuth/External login providers (Google, Facebook, etc.)
                var logins = await _userManager.GetLoginsAsync(user);
                foreach (var login in logins)
                {
                    // Remove each external login association
                    var result = await _userManager.RemoveLoginAsync(user, login.LoginProvider, login.ProviderKey);
                    if (!result.Succeeded)
                    {
                        // Log warning if external login removal fails, but continue with deletion
                        _logger.LogWarning("Failed to remove external login {Provider} for user {UserId}", login.LoginProvider, userId);
                    }
                }

                // 4. Finally delete the user from Identity system
                // This removes the user from ASP.NET Core Identity tables
                var deleteResult = await _userManager.DeleteAsync(user);
                if (deleteResult.Succeeded)
                {
                    // Commit transaction only if all previous operations succeeded
                    await transaction.CommitAsync();
                    _logger.LogInformation("Successfully deleted user account {UserId}", userId);
                    return true;
                }
                else
                {
                    // Rollback transaction if user deletion fails
                    // This ensures database consistency - no orphaned data
                    await transaction.RollbackAsync();
                    _logger.LogError("Failed to delete user {UserId}: {Errors}", 
                        userId, string.Join(", ", deleteResult.Errors.Select(e => e.Description)));
                    return false;
                }
            }
            catch (Exception ex)
            {
                // Rollback transaction on any exception
                // Prevents partial deletion and maintains database integrity
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Exception occurred while deleting user account {UserId}", userId);
                return false;
            }
        }
    }
}