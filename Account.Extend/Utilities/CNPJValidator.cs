using System;
using System.Linq;

namespace YourCompany.Dynamics365.Account.Extend.Utilities
{
    /// <summary>
    /// Utility class for CNPJ (Cadastro Nacional da Pessoa Jurídica) validation.
    /// CNPJ is a Brazilian tax ID for legal entities.
    /// Format: XX.XXX.XXX/XXXX-XX or XXXXXXXXXXXXXX (14 digits)
    /// </summary>
    public static class CNPJValidator
    {
        /// <summary>
        /// Validates a CNPJ string.
        /// </summary>
        /// <param name="cnpj">CNPJ string (formatted or unformatted)</param>
        /// <returns>True if CNPJ is valid; otherwise false</returns>
        public static bool IsValid(string cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj))
                return false;

            // Remove common formatting characters
            cnpj = cnpj.Replace(".", "").Replace("/", "").Replace("-", "").Trim();

            // CNPJ must have exactly 14 digits
            if (cnpj.Length != 14 || !cnpj.All(char.IsDigit))
                return false;

            // Check if all digits are the same (invalid CNPJ)
            if (cnpj.Distinct().Count() == 1)
                return false;

            // Calculate first verification digit
            int[] multiplier1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int sum = 0;

            for (int i = 0; i < 12; i++)
                sum += int.Parse(cnpj[i].ToString()) * multiplier1[i];

            int remainder = sum % 11;
            int firstDigit = remainder < 2 ? 0 : 11 - remainder;

            // Calculate second verification digit
            int[] multiplier2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            sum = 0;

            for (int i = 0; i < 13; i++)
                sum += int.Parse(cnpj[i].ToString()) * multiplier2[i];

            remainder = sum % 11;
            int secondDigit = remainder < 2 ? 0 : 11 - remainder;

            // Verify if calculated digits match the CNPJ's check digits
            return cnpj[12] == char.GetNumericValue(firstDigit).ToString()[0] &&
                   cnpj[13] == char.GetNumericValue(secondDigit).ToString()[0];
        }

        /// <summary>
        /// Formats a CNPJ string to the standard format: XX.XXX.XXX/XXXX-XX
        /// </summary>
        /// <param name="cnpj">CNPJ string (unformatted)</param>
        /// <returns>Formatted CNPJ or original string if invalid</returns>
        public static string Format(string cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj))
                return cnpj;

            cnpj = cnpj.Replace(".", "").Replace("/", "").Replace("-", "").Trim();

            if (cnpj.Length != 14 || !cnpj.All(char.IsDigit))
                return cnpj;

            return $"{cnpj.Substring(0, 2)}.{cnpj.Substring(2, 3)}.{cnpj.Substring(5, 3)}/{cnpj.Substring(8, 4)}-{cnpj.Substring(12)}";
        }
    }
}
