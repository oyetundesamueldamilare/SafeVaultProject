using System.Text.RegularExpressions;
using System.Text.Encodings.Web;

namespace SafeVaultProject
{


    public static class InputSanitizer
    {
        public static string Sanitize(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            // Strip HTML tags
            string sanitized = Regex.Replace(input, "<.*?>", string.Empty);

            // Encode to prevent script injection
            return HtmlEncoder.Default.Encode(sanitized.Trim());
        }
    }
}
