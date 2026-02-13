using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using fitFusionApp2;
using fitFusionApp2.Models;

namespace fitFusionApp2.Tests
{
    /// <summary>
    /// Comprehensive tests for all validation methods in PersonalDetails class
    /// </summary>
    [TestClass]
    public class ValidationTests
    {
        private PersonalDetails personalDetails;

        /// <summary>
        /// Initialize test setup - create PersonalDetails instance before each test
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            // Create a new instance of PersonalDetails form for each test
            // We need to suppress MessageBox calls for testing
            personalDetails = new PersonalDetails();
        }

        /// <summary>
        /// Cleanup after each test
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
            if (personalDetails != null)
            {
                personalDetails.Dispose();
                personalDetails = null;
            }
        }

        #region ValidateForename Tests

        /// <summary>
        /// Test that a valid forename (letters only) passes validation
        /// </summary>
        [TestMethod]
        public void ValidateForename_ValidLettersOnly_ReturnsTrue()
        {
            // Arrange
            string validForename = "John";

            // Act
            bool result = personalDetails.ValidateForename(validForename);

            // Assert
            Assert.IsTrue(result, "Valid forename with letters only should pass validation");
        }

        /// <summary>
        /// Test that a forename with spaces is accepted
        /// </summary>
        [TestMethod]
        public void ValidateForename_WithSpaces_ReturnsTrue()
        {
            // Arrange
            string forenameWithSpaces = "Mary Jane";

            // Act
            bool result = personalDetails.ValidateForename(forenameWithSpaces);

            // Assert
            Assert.IsTrue(result, "Forename with spaces should pass validation");
        }

        /// <summary>
        /// Test that a forename with numbers fails validation
        /// </summary>
        [TestMethod]
        public void ValidateForename_WithNumbers_ReturnsFalse()
        {
            // Arrange
            string forenameWithNumbers = "John123";

            // Act
            bool result = personalDetails.ValidateForename(forenameWithNumbers);

            // Assert
            Assert.IsFalse(result, "Forename with numbers should fail validation");
        }

        /// <summary>
        /// Test that a forename with special characters fails validation
        /// </summary>
        [TestMethod]
        public void ValidateForename_WithSpecialCharacters_ReturnsFalse()
        {
            // Arrange
            string forenameWithSpecialChars = "John@";

            // Act
            bool result = personalDetails.ValidateForename(forenameWithSpecialChars);

            // Assert
            Assert.IsFalse(result, "Forename with special characters should fail validation");
        }

        /// <summary>
        /// Test that an empty forename fails validation
        /// </summary>
        [TestMethod]
        public void ValidateForename_Empty_ReturnsFalse()
        {
            // Arrange
            string emptyForename = "";

            // Act
            bool result = personalDetails.ValidateForename(emptyForename);

            // Assert
            Assert.IsFalse(result, "Empty forename should fail validation");
        }

        /// <summary>
        /// Test that a whitespace-only forename fails validation
        /// </summary>
        [TestMethod]
        public void ValidateForename_WhitespaceOnly_ReturnsFalse()
        {
            // Arrange
            string whitespaceForename = "   ";

            // Act
            bool result = personalDetails.ValidateForename(whitespaceForename);

            // Assert
            Assert.IsFalse(result, "Whitespace-only forename should fail validation");
        }

        #endregion

        #region ValidateSurname Tests

        /// <summary>
        /// Test that a valid surname in uppercase passes validation
        /// </summary>
        [TestMethod]
        public void ValidateSurname_ValidUppercase_ReturnsTrue()
        {
            // Arrange
            string validSurname = "SMITH";

            // Act
            bool result = personalDetails.ValidateSurname(validSurname);

            // Assert
            Assert.IsTrue(result, "Valid uppercase surname should pass validation");
        }

        /// <summary>
        /// Test that a surname with spaces in uppercase passes validation
        /// </summary>
        [TestMethod]
        public void ValidateSurname_WithSpacesInUppercase_ReturnsTrue()
        {
            // Arrange
            string surnameWithSpaces = "VAN DYKE";

            // Act
            bool result = personalDetails.ValidateSurname(surnameWithSpaces);

            // Assert
            Assert.IsTrue(result, "Surname with spaces in uppercase should pass validation");
        }

        /// <summary>
        /// Test that a mixed case surname fails validation
        /// </summary>
        [TestMethod]
        public void ValidateSurname_MixedCase_ReturnsFalse()
        {
            // Arrange
            string mixedCaseSurname = "Smith";

            // Act
            bool result = personalDetails.ValidateSurname(mixedCaseSurname);

            // Assert
            Assert.IsFalse(result, "Mixed case surname should fail validation");
        }

        /// <summary>
        /// Test that a lowercase surname fails validation
        /// </summary>
        [TestMethod]
        public void ValidateSurname_Lowercase_ReturnsFalse()
        {
            // Arrange
            string lowercaseSurname = "smith";

            // Act
            bool result = personalDetails.ValidateSurname(lowercaseSurname);

            // Assert
            Assert.IsFalse(result, "Lowercase surname should fail validation");
        }

        /// <summary>
        /// Test that a surname with numbers fails validation
        /// </summary>
        [TestMethod]
        public void ValidateSurname_WithNumbers_ReturnsFalse()
        {
            // Arrange
            string surnameWithNumbers = "SMITH123";

            // Act
            bool result = personalDetails.ValidateSurname(surnameWithNumbers);

            // Assert
            Assert.IsFalse(result, "Surname with numbers should fail validation");
        }

        /// <summary>
        /// Test that an empty surname fails validation
        /// </summary>
        [TestMethod]
        public void ValidateSurname_Empty_ReturnsFalse()
        {
            // Arrange
            string emptySurname = "";

            // Act
            bool result = personalDetails.ValidateSurname(emptySurname);

            // Assert
            Assert.IsFalse(result, "Empty surname should fail validation");
        }

        #endregion

        #region ValidatePhoneNumber Tests

        /// <summary>
        /// Test that a valid 10-digit phone number passes validation
        /// </summary>
        [TestMethod]
        public void ValidatePhoneNumber_Valid10Digits_ReturnsTrue()
        {
            // Arrange
            string validPhone = "0123456789";

            // Act
            bool result = personalDetails.ValidatePhoneNumber(validPhone);

            // Assert
            Assert.IsTrue(result, "Valid 10-digit phone number should pass validation");
        }

        /// <summary>
        /// Test that a 9-digit phone number fails validation
        /// </summary>
        [TestMethod]
        public void ValidatePhoneNumber_9Digits_ReturnsFalse()
        {
            // Arrange
            string nineDigitPhone = "012345678";

            // Act
            bool result = personalDetails.ValidatePhoneNumber(nineDigitPhone);

            // Assert
            Assert.IsFalse(result, "9-digit phone number should fail validation");
        }

        /// <summary>
        /// Test that an 11-digit phone number fails validation
        /// </summary>
        [TestMethod]
        public void ValidatePhoneNumber_11Digits_ReturnsFalse()
        {
            // Arrange
            string elevenDigitPhone = "01234567890";

            // Act
            bool result = personalDetails.ValidatePhoneNumber(elevenDigitPhone);

            // Assert
            Assert.IsFalse(result, "11-digit phone number should fail validation");
        }

        /// <summary>
        /// Test that a phone number with hyphens fails validation
        /// </summary>
        [TestMethod]
        public void ValidatePhoneNumber_WithHyphens_ReturnsFalse()
        {
            // Arrange
            string phoneWithHyphens = "012-345-6789";

            // Act
            bool result = personalDetails.ValidatePhoneNumber(phoneWithHyphens);

            // Assert
            Assert.IsFalse(result, "Phone number with hyphens should fail validation");
        }

        /// <summary>
        /// Test that a phone number with spaces fails validation
        /// </summary>
        [TestMethod]
        public void ValidatePhoneNumber_WithSpaces_ReturnsFalse()
        {
            // Arrange
            string phoneWithSpaces = "0123 456 789";

            // Act
            bool result = personalDetails.ValidatePhoneNumber(phoneWithSpaces);

            // Assert
            Assert.IsFalse(result, "Phone number with spaces should fail validation");
        }

        /// <summary>
        /// Test that a phone number with letters fails validation
        /// </summary>
        [TestMethod]
        public void ValidatePhoneNumber_WithLetters_ReturnsFalse()
        {
            // Arrange
            string phoneWithLetters = "012345678A";

            // Act
            bool result = personalDetails.ValidatePhoneNumber(phoneWithLetters);

            // Assert
            Assert.IsFalse(result, "Phone number with letters should fail validation");
        }

        #endregion

        #region ValidateAge Tests

        /// <summary>
        /// Test that a valid age between 16-99 passes validation
        /// </summary>
        [TestMethod]
        public void ValidateAge_ValidAge_ReturnsTrue()
        {
            // Arrange
            string validAge = "25";

            // Act
            bool result = personalDetails.ValidateAge(validAge);

            // Assert
            Assert.IsTrue(result, "Valid age should pass validation");
        }

        /// <summary>
        /// Test that minimum age (16) passes validation
        /// </summary>
        [TestMethod]
        public void ValidateAge_MinimumAge16_ReturnsTrue()
        {
            // Arrange
            string minAge = "16";

            // Act
            bool result = personalDetails.ValidateAge(minAge);

            // Assert
            Assert.IsTrue(result, "Minimum age of 16 should pass validation");
        }

        /// <summary>
        /// Test that maximum valid age (99) passes validation
        /// </summary>
        [TestMethod]
        public void ValidateAge_MaximumValidAge99_ReturnsTrue()
        {
            // Arrange
            string maxAge = "99";

            // Act
            bool result = personalDetails.ValidateAge(maxAge);

            // Assert
            Assert.IsTrue(result, "Maximum valid age of 99 should pass validation");
        }

        /// <summary>
        /// Test that below minimum age (15) fails validation
        /// </summary>
        [TestMethod]
        public void ValidateAge_BelowMinimum15_ReturnsFalse()
        {
            // Arrange
            string belowMinAge = "15";

            // Act
            bool result = personalDetails.ValidateAge(belowMinAge);

            // Assert
            Assert.IsFalse(result, "Age below minimum (15) should fail validation");
        }

        /// <summary>
        /// Test that at or above maximum age (100) fails validation
        /// </summary>
        [TestMethod]
        public void ValidateAge_AtOrAboveMaximum100_ReturnsFalse()
        {
            // Arrange
            string atMaxAge = "100";

            // Act
            bool result = personalDetails.ValidateAge(atMaxAge);

            // Assert
            Assert.IsFalse(result, "Age at or above maximum (100) should fail validation");
        }

        /// <summary>
        /// Test that non-numeric age fails validation
        /// </summary>
        [TestMethod]
        public void ValidateAge_NonNumeric_ReturnsFalse()
        {
            // Arrange
            string nonNumericAge = "twenty";

            // Act
            bool result = personalDetails.ValidateAge(nonNumericAge);

            // Assert
            Assert.IsFalse(result, "Non-numeric age should fail validation");
        }

        /// <summary>
        /// Test that decimal age fails validation
        /// </summary>
        [TestMethod]
        public void ValidateAge_Decimal_ReturnsFalse()
        {
            // Arrange
            string decimalAge = "25.5";

            // Act
            bool result = personalDetails.ValidateAge(decimalAge);

            // Assert
            Assert.IsFalse(result, "Decimal age should fail validation");
        }

        /// <summary>
        /// Test that negative age fails validation
        /// </summary>
        [TestMethod]
        public void ValidateAge_Negative_ReturnsFalse()
        {
            // Arrange
            string negativeAge = "-25";

            // Act
            bool result = personalDetails.ValidateAge(negativeAge);

            // Assert
            Assert.IsFalse(result, "Negative age should fail validation");
        }

        #endregion

        #region ValidateEmail Tests

        /// <summary>
        /// Test that a valid email format passes validation
        /// </summary>
        [TestMethod]
        public void ValidateEmail_ValidFormat_ReturnsTrue()
        {
            // Arrange
            string validEmail = "test@example.com";

            // Act
            bool result = personalDetails.ValidateEmail(validEmail);

            // Assert
            Assert.IsTrue(result, "Valid email format should pass validation");
        }

        /// <summary>
        /// Test that an email with subdomain passes validation
        /// </summary>
        [TestMethod]
        public void ValidateEmail_WithSubdomain_ReturnsTrue()
        {
            // Arrange
            string emailWithSubdomain = "user@mail.example.com";

            // Act
            bool result = personalDetails.ValidateEmail(emailWithSubdomain);

            // Assert
            Assert.IsTrue(result, "Email with subdomain should pass validation");
        }

        /// <summary>
        /// Test that an email with plus sign passes validation
        /// </summary>
        [TestMethod]
        public void ValidateEmail_WithPlusSign_ReturnsTrue()
        {
            // Arrange
            string emailWithPlus = "user+tag@example.com";

            // Act
            bool result = personalDetails.ValidateEmail(emailWithPlus);

            // Assert
            Assert.IsTrue(result, "Email with plus sign should pass validation");
        }

        /// <summary>
        /// Test that an email without @ symbol fails validation
        /// </summary>
        [TestMethod]
        public void ValidateEmail_WithoutAtSymbol_ReturnsFalse()
        {
            // Arrange
            string emailWithoutAt = "userexample.com";

            // Act
            bool result = personalDetails.ValidateEmail(emailWithoutAt);

            // Assert
            Assert.IsFalse(result, "Email without @ symbol should fail validation");
        }

        /// <summary>
        /// Test that an email without username fails validation
        /// </summary>
        [TestMethod]
        public void ValidateEmail_WithoutUsername_ReturnsFalse()
        {
            // Arrange
            string emailWithoutUsername = "@example.com";

            // Act
            bool result = personalDetails.ValidateEmail(emailWithoutUsername);

            // Assert
            Assert.IsFalse(result, "Email without username should fail validation");
        }

        /// <summary>
        /// Test that an email without domain fails validation
        /// </summary>
        [TestMethod]
        public void ValidateEmail_WithoutDomain_ReturnsFalse()
        {
            // Arrange
            string emailWithoutDomain = "user@";

            // Act
            bool result = personalDetails.ValidateEmail(emailWithoutDomain);

            // Assert
            Assert.IsFalse(result, "Email without domain should fail validation");
        }

        /// <summary>
        /// Test that an email without extension fails validation
        /// </summary>
        [TestMethod]
        public void ValidateEmail_WithoutExtension_ReturnsFalse()
        {
            // Arrange
            string emailWithoutExtension = "user@example";

            // Act
            bool result = personalDetails.ValidateEmail(emailWithoutExtension);

            // Assert
            Assert.IsFalse(result, "Email without extension should fail validation");
        }

        /// <summary>
        /// Test that an email with short extension (1 char) fails validation
        /// </summary>
        [TestMethod]
        public void ValidateEmail_WithShortExtension_ReturnsFalse()
        {
            // Arrange
            string emailWithShortExtension = "user@example.c";

            // Act
            bool result = personalDetails.ValidateEmail(emailWithShortExtension);

            // Assert
            Assert.IsFalse(result, "Email with short extension should fail validation");
        }

        #endregion

        #region ValidatePostCode Tests

        /// <summary>
        /// Test that a valid UK postcode format passes validation (A9 9AA)
        /// </summary>
        [TestMethod]
        public void ValidatePostCode_ValidFormat_A9_9AA_ReturnsTrue()
        {
            // Arrange
            string validPostcode = "M1 1AE";

            // Act
            bool result = personalDetails.ValidatePostCode(validPostcode);

            // Assert
            Assert.IsTrue(result, "Valid UK postcode (A9 9AA) should pass validation");
        }

        /// <summary>
        /// Test that a valid UK postcode format passes validation (A99 9AA)
        /// </summary>
        [TestMethod]
        public void ValidatePostCode_ValidFormat_A99_9AA_ReturnsTrue()
        {
            // Arrange
            string validPostcode = "B33 8TH";

            // Act
            bool result = personalDetails.ValidatePostCode(validPostcode);

            // Assert
            Assert.IsTrue(result, "Valid UK postcode (A99 9AA) should pass validation");
        }

        /// <summary>
        /// Test that a valid UK postcode format passes validation (AA9 9AA)
        /// </summary>
        [TestMethod]
        public void ValidatePostCode_ValidFormat_AA9_9AA_ReturnsTrue()
        {
            // Arrange
            string validPostcode = "CR2 6XH";

            // Act
            bool result = personalDetails.ValidatePostCode(validPostcode);

            // Assert
            Assert.IsTrue(result, "Valid UK postcode (AA9 9AA) should pass validation");
        }

        /// <summary>
        /// Test that a valid UK postcode format passes validation (AA99 9AA)
        /// </summary>
        [TestMethod]
        public void ValidatePostCode_ValidFormat_AA99_9AA_ReturnsTrue()
        {
            // Arrange
            string validPostcode = "DN55 1PT";

            // Act
            bool result = personalDetails.ValidatePostCode(validPostcode);

            // Assert
            Assert.IsTrue(result, "Valid UK postcode (AA99 9AA) should pass validation");
        }

        /// <summary>
        /// Test that a valid UK postcode format passes validation (A9A 9AA)
        /// </summary>
        [TestMethod]
        public void ValidatePostCode_ValidFormat_A9A_9AA_ReturnsTrue()
        {
            // Arrange
            string validPostcode = "W1A 0AX";

            // Act
            bool result = personalDetails.ValidatePostCode(validPostcode);

            // Assert
            Assert.IsTrue(result, "Valid UK postcode (A9A 9AA) should pass validation");
        }

        /// <summary>
        /// Test that a valid UK postcode format passes validation (AA9A 9AA)
        /// </summary>
        [TestMethod]
        public void ValidatePostCode_ValidFormat_AA9A_9AA_ReturnsTrue()
        {
            // Arrange
            string validPostcode = "EC1A 1BB";

            // Act
            bool result = personalDetails.ValidatePostCode(validPostcode);

            // Assert
            Assert.IsTrue(result, "Valid UK postcode (AA9A 9AA) should pass validation");
        }

        /// <summary>
        /// Test that a lowercase postcode is accepted (converted to uppercase)
        /// </summary>
        [TestMethod]
        public void ValidatePostCode_Lowercase_ReturnsTrue()
        {
            // Arrange
            string lowercasePostcode = "sw1a 1aa";

            // Act
            bool result = personalDetails.ValidatePostCode(lowercasePostcode);

            // Assert
            Assert.IsTrue(result, "Lowercase postcode should be accepted (converted to uppercase)");
        }

        /// <summary>
        /// Test that a postcode without space passes validation
        /// </summary>
        [TestMethod]
        public void ValidatePostCode_WithoutSpace_ReturnsTrue()
        {
            // Arrange
            string postcodeWithoutSpace = "SW1A1AA";

            // Act
            bool result = personalDetails.ValidatePostCode(postcodeWithoutSpace);

            // Assert
            Assert.IsTrue(result, "Postcode without space should pass validation");
        }

        /// <summary>
        /// Test that an invalid postcode with numbers only fails validation
        /// </summary>
        [TestMethod]
        public void ValidatePostCode_NumbersOnly_ReturnsFalse()
        {
            // Arrange
            string numbersOnlyPostcode = "12345";

            // Act
            bool result = personalDetails.ValidatePostCode(numbersOnlyPostcode);

            // Assert
            Assert.IsFalse(result, "Postcode with numbers only should fail validation");
        }

        /// <summary>
        /// Test that an incomplete postcode fails validation
        /// </summary>
        [TestMethod]
        public void ValidatePostCode_Incomplete_ReturnsFalse()
        {
            // Arrange
            string incompletePostcode = "SW1";

            // Act
            bool result = personalDetails.ValidatePostCode(incompletePostcode);

            // Assert
            Assert.IsFalse(result, "Incomplete postcode should fail validation");
        }

        #endregion

        #region ValidateHouseNumber Tests

        /// <summary>
        /// Test that a valid numeric house number passes validation
        /// </summary>
        [TestMethod]
        public void ValidateHouseNumber_ValidNumeric_ReturnsTrue()
        {
            // Arrange
            string validHouseNumber = "123";

            // Act
            bool result = personalDetails.ValidateHouseNumber(validHouseNumber);

            // Assert
            Assert.IsTrue(result, "Valid numeric house number should pass validation");
        }

        /// <summary>
        /// Test that a single digit house number passes validation
        /// </summary>
        [TestMethod]
        public void ValidateHouseNumber_SingleDigit_ReturnsTrue()
        {
            // Arrange
            string singleDigitHouseNumber = "5";

            // Act
            bool result = personalDetails.ValidateHouseNumber(singleDigitHouseNumber);

            // Assert
            Assert.IsTrue(result, "Single digit house number should pass validation");
        }

        /// <summary>
        /// Test that a large house number passes validation
        /// </summary>
        [TestMethod]
        public void ValidateHouseNumber_LargeNumber_ReturnsTrue()
        {
            // Arrange
            string largeHouseNumber = "9999";

            // Act
            bool result = personalDetails.ValidateHouseNumber(largeHouseNumber);

            // Assert
            Assert.IsTrue(result, "Large house number should pass validation");
        }

        /// <summary>
        /// Test that a house number with letters fails validation
        /// </summary>
        [TestMethod]
        public void ValidateHouseNumber_WithLetters_ReturnsFalse()
        {
            // Arrange
            string houseNumberWithLetters = "123A";

            // Act
            bool result = personalDetails.ValidateHouseNumber(houseNumberWithLetters);

            // Assert
            Assert.IsFalse(result, "House number with letters should fail validation");
        }

        /// <summary>
        /// Test that an empty house number fails validation
        /// </summary>
        [TestMethod]
        public void ValidateHouseNumber_Empty_ReturnsFalse()
        {
            // Arrange
            string emptyHouseNumber = "";

            // Act
            bool result = personalDetails.ValidateHouseNumber(emptyHouseNumber);

            // Assert
            Assert.IsFalse(result, "Empty house number should fail validation");
        }

        /// <summary>
        /// Test that a negative house number fails validation
        /// </summary>
        [TestMethod]
        public void ValidateHouseNumber_Negative_ReturnsFalse()
        {
            // Arrange
            string negativeHouseNumber = "-5";

            // Act
            bool result = personalDetails.ValidateHouseNumber(negativeHouseNumber);

            // Assert
            Assert.IsFalse(result, "Negative house number should fail validation");
        }

        #endregion
    }
}
