// File: Models/User.cs
// ----------------------------------------------------------
// This file defines the User model class, which extends the
// ASP.NET Core IdentityUser class to include additional custom
// properties for the BudgetBuddy application.
//
// This class represents an authenticated user in the system,
// including personal details, profile settings, and related
// financial data (e.g., transactions and accounts).
// ----------------------------------------------------------

using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BudgetBuddy.Models
{
    // The User class inherits from IdentityUser, which provides
    // built-in authentication fields such as:
    // - Id
    // - UserName
    // - Email
    // - PasswordHash
    // - PhoneNumber, etc.
    //
    // Extending IdentityUser allows the application to add
    // domain-specific attributes for richer functionality.
    public class User : IdentityUser
    {
        // ----------------------------------------------------------
        // 🔹 FullName Property
        // ----------------------------------------------------------
        // Stores the user's full name (first and last name).
        // Required attribute ensures that this field cannot be null
        // during registration or profile creation.
        [Required]
        public string FullName { get; set; } = string.Empty;
        
        // ----------------------------------------------------------
        // 🔹 ProfileInitials Property
        // ----------------------------------------------------------
        // Stores the user's initials (e.g., "JD" for John Doe).
        // This is used primarily for quick identification in the UI,
        // such as avatars, headers, or notifications.
        public string ProfileInitials { get; set; } = string.Empty;

        // ----------------------------------------------------------
        // 🔹 ProfileImageUrl Property
        // ----------------------------------------------------------
        // Optional field that stores the path or URL to the user's
        // uploaded profile image. Nullable (?) since not all users
        // may choose to upload a photo.
        public string? ProfileImageUrl { get; set; }
        
        // ----------------------------------------------------------
        // 🔹 CreatedAt Property
        // ----------------------------------------------------------
        // Automatically records the date and time when the user
        // account was created. Stored in UTC to maintain consistency
        // across time zones.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // ----------------------------------------------------------
        // 🔹 Navigation Properties
        // ----------------------------------------------------------
        // These collections define one-to-many relationships between
        // the User and other entities in the application.
        // Each User can have multiple Transactions and Accounts.
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
        public List<Account> Accounts { get; set; } = new List<Account>();
    }
}
