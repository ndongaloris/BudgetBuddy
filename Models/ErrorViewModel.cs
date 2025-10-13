// File: Models/ErrorViewModel.cs
// ----------------------------------------------------------
// This model is used to represent error information displayed
// on the error page (e.g., /Error view in ASP.NET Core apps).
// It provides diagnostic details that help trace specific
// requests or exceptions during runtime.
// ----------------------------------------------------------

namespace BudgetBuddy.Models
{
    // The ErrorViewModel class provides a structured way to
    // pass error details from controllers to the error view.
    public class ErrorViewModel
    {
        // ----------------------------------------------------------
        // 🔹 RequestId Property
        // ----------------------------------------------------------
        // A unique identifier for the current HTTP request.
        // This ID helps developers trace specific errors when
        // reviewing server logs or debugging issues.
        // The nullable (?) type allows the property to be empty
        // if no request ID is available.
        public string? RequestId { get; set; }

        // ----------------------------------------------------------
        // 🔹 ShowRequestId Computed Property
        // ----------------------------------------------------------
        // Returns true if the RequestId property is not null or empty.
        // Used in views (e.g., Error.cshtml) to conditionally display
        // the request identifier when available.
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
