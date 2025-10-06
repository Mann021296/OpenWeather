using System;

namespace OpenWeather.Models
{
    // Error page data
    public class ErrorViewModel
    {
        public string RequestId { get; set; }
        public string ErrorMessage { get; set; }
        public string ErrorTitle { get; set; }

        // Show request ID if we have one
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        // Show error message if we have one
        public bool ShowErrorMessage => !string.IsNullOrEmpty(ErrorMessage);

        // Show error title if we have one
        public bool ShowErrorTitle => !string.IsNullOrEmpty(ErrorTitle);
    }
}
