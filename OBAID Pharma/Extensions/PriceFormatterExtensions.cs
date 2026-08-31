namespace OBAID_Pharma.Web.Extensions
{
    /// <summary>
    /// Helper for formatting prices in Egyptian Pounds (EGP / ج.م).
    /// Ensures consistent currency display regardless of CurrentCulture.
    /// </summary>
    public static class PriceFormatterExtensions
    {
        /// <summary>
        /// Format a decimal amount as EGP with language-specific currency symbol.
        /// </summary>
        /// <param name="amount">The amount to format</param>
        /// <param name="isAr">True for Arabic format (ج.م), false for English (EGP)</param>
        /// <returns>Formatted string like "150.00 EGP" or "150.00 ج.م"</returns>
        public static string FormatEgp(this decimal amount, bool isAr = false)
        {
            string currencySymbol = isAr ? "ج.م" : "EGP";
            return $"{amount:F2} {currencySymbol}";
        }

        /// <summary>
        /// Format a decimal amount as EGP based on current UI culture.
        /// </summary>
        /// <param name="amount">The amount to format</param>
        /// <returns>Formatted string with appropriate language-specific currency symbol</returns>
        public static string FormatEgp(this decimal amount)
        {
            bool isAr = System.Globalization.CultureInfo.CurrentUICulture.Name == "ar";
            return amount.FormatEgp(isAr);
        }

        /// <summary>
        /// Format a nullable decimal amount as EGP. Returns empty string if null.
        /// </summary>
        /// <param name="amount">The amount to format (may be null)</param>
        /// <param name="isAr">True for Arabic format, false for English</param>
        /// <returns>Formatted string or empty string if amount is null</returns>
        public static string FormatEgpOrEmpty(this decimal? amount, bool isAr = false)
        {
            return amount.HasValue ? amount.Value.FormatEgp(isAr) : "";
        }

        /// <summary>
        /// Format a nullable decimal amount as EGP based on current UI culture.
        /// </summary>
        /// <param name="amount">The amount to format (may be null)</param>
        /// <returns>Formatted string or empty string if amount is null</returns>
        public static string FormatEgpOrEmpty(this decimal? amount)
        {
            if (!amount.HasValue) return "";
            bool isAr = System.Globalization.CultureInfo.CurrentUICulture.Name == "ar";
            return amount.Value.FormatEgp(isAr);
        }
    }
}
