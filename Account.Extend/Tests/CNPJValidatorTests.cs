using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using YourCompany.Dynamics365.Account.Extend.Utilities;

namespace YourCompany.Dynamics365.Account.Extend.Tests
{
    /// <summary>
    /// Unit tests for CNPJ validation logic.
    /// 
    /// Note: This uses MSTest framework. Adjust imports if using xUnit or NUnit.
    /// </summary>
    [TestClass]
    public class CNPJValidatorTests
    {
        // Valid test CNPJ: 11.222.333/0001-81
        private const string VALID_CNPJ_FORMATTED = "11.222.333/0001-81";
        private const string VALID_CNPJ_UNFORMATTED = "11222333000181";

        [TestMethod]
        [Description("Valid formatted CNPJ should pass validation")]
        public void ValidFormattedCNPJ_ShouldPassValidation()
        {
            // Arrange
            string cnpj = VALID_CNPJ_FORMATTED;

            // Act
            bool result = CNPJValidator.IsValid(cnpj);

            // Assert
            Assert.IsTrue(result, $"Expected {cnpj} to be valid");
        }

        [TestMethod]
        [Description("Valid unformatted CNPJ should pass validation")]
        public void ValidUnformattedCNPJ_ShouldPassValidation()
        {
            // Arrange
            string cnpj = VALID_CNPJ_UNFORMATTED;

            // Act
            bool result = CNPJValidator.IsValid(cnpj);

            // Assert
            Assert.IsTrue(result, $"Expected {cnpj} to be valid");
        }

        [TestMethod]
        [Description("CNPJ with all identical digits should fail validation")]
        public void IdenticalDigitsCNPJ_ShouldFailValidation()
        {
            // Arrange
            string[] invalidCNPJs = 
            { 
                "11.111.111/1111-11",
                "00000000000000",
                "22.222.222/2222-22"
            };

            // Act & Assert
            foreach (var cnpj in invalidCNPJs)
            {
                bool result = CNPJValidator.IsValid(cnpj);
                Assert.IsFalse(result, $"Expected {cnpj} to be invalid (identical digits)");
            }
        }

        [TestMethod]
        [Description("CNPJ with incorrect check digits should fail validation")]
        public void IncorrectCheckDigits_ShouldFailValidation()
        {
            // Arrange
            string invalidCNPJ = "11.222.333/0001-80"; // Last digit should be 81, not 80

            // Act
            bool result = CNPJValidator.IsValid(invalidCNPJ);

            // Assert
            Assert.IsFalse(result, $"Expected {invalidCNPJ} to be invalid (wrong check digit)");
        }

        [TestMethod]
        [Description("CNPJ with fewer than 14 digits should fail validation")]
        public void InsufficientDigits_ShouldFailValidation()
        {
            // Arrange
            string invalidCNPJ = "11222333000"; // Only 11 digits

            // Act
            bool result = CNPJValidator.IsValid(invalidCNPJ);

            // Assert
            Assert.IsFalse(result, $"Expected {invalidCNPJ} to be invalid (insufficient digits)");
        }

        [TestMethod]
        [Description("CNPJ with more than 14 digits should fail validation")]
        public void ExcessiveDigits_ShouldFailValidation()
        {
            // Arrange
            string invalidCNPJ = "112223330001811111"; // More than 14 digits

            // Act
            bool result = CNPJValidator.IsValid(invalidCNPJ);

            // Assert
            Assert.IsFalse(result, $"Expected {invalidCNPJ} to be invalid (excessive digits)");
        }

        [TestMethod]
        [Description("Null CNPJ should fail validation")]
        public void NullCNPJ_ShouldFailValidation()
        {
            // Act
            bool result = CNPJValidator.IsValid(null);

            // Assert
            Assert.IsFalse(result, "Expected null CNPJ to be invalid");
        }

        [TestMethod]
        [Description("Empty CNPJ should fail validation")]
        public void EmptyCNPJ_ShouldFailValidation()
        {
            // Arrange
            string cnpj = "";

            // Act
            bool result = CNPJValidator.IsValid(cnpj);

            // Assert
            Assert.IsFalse(result, "Expected empty CNPJ to be invalid");
        }

        [TestMethod]
        [Description("Whitespace CNPJ should fail validation")]
        public void WhitespaceCNPJ_ShouldFailValidation()
        {
            // Arrange
            string cnpj = "   ";

            // Act
            bool result = CNPJValidator.IsValid(cnpj);

            // Assert
            Assert.IsFalse(result, "Expected whitespace CNPJ to be invalid");
        }

        [TestMethod]
        [Description("CNPJ with letters should fail validation")]
        public void AlphanumericCNPJ_ShouldFailValidation()
        {
            // Arrange
            string cnpj = "AA.222.333/0001-81";

            // Act
            bool result = CNPJValidator.IsValid(cnpj);

            // Assert
            Assert.IsFalse(result, $"Expected {cnpj} to be invalid (contains letters)");
        }

        [TestMethod]
        [Description("Valid CNPJ should format correctly")]
        public void FormatValidCNPJ_ShouldReturnFormatted()
        {
            // Arrange
            string unformatted = VALID_CNPJ_UNFORMATTED;
            string expected = VALID_CNPJ_FORMATTED;

            // Act
            string result = CNPJValidator.Format(unformatted);

            // Assert
            Assert.AreEqual(expected, result, $"Expected formatted {expected}, got {result}");
        }

        [TestMethod]
        [Description("Already formatted CNPJ should remain unchanged after format")]
        public void FormatAlreadyFormatted_ShouldRemainUnchanged()
        {
            // Arrange
            string formatted = VALID_CNPJ_FORMATTED;

            // Act
            string result = CNPJValidator.Format(formatted);

            // Assert
            Assert.AreEqual(formatted, result, "Already formatted CNPJ should not change");
        }

        [TestMethod]
        [Description("Invalid CNPJ should be returned as-is when formatting")]
        public void FormatInvalidCNPJ_ShouldReturnAsIs()
        {
            // Arrange
            string invalid = "12345"; // Invalid

            // Act
            string result = CNPJValidator.Format(invalid);

            // Assert
            Assert.AreEqual(invalid, result, "Invalid CNPJ should be returned unchanged");
        }
    }
}
