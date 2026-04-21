using Finanzauto.Plaza.Application.Commons.Utilities;

namespace Finanzauto.Plaza.API.Helpers
{
    public static class SurveyRequestExtension
    {
        public static (string? CreditNumber, string? LicensePlate) Decode(string? rawCredit, string? rawLicense)
        {
            string? decodedCredit = !string.IsNullOrEmpty(rawCredit)
                ? Base64Utils.DecodeToString(rawCredit)
                : null;

            string? decodedLicense = !string.IsNullOrEmpty(rawLicense)
                ? Base64Utils.DecodeToString(rawLicense)
                : null;

            return (decodedCredit, decodedLicense);
        }

        public static bool IsCase(string? decodedLicensePlate)
        {
            if (!string.IsNullOrEmpty(decodedLicensePlate))
            {
                var parts = decodedLicensePlate.Split('-');
                if (parts.Length > 0 && parts[0].Equals("ACF", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
