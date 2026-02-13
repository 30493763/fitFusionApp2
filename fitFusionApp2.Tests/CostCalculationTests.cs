using System;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using fitFusionApp2;
using fitFusionApp2.Models;

namespace fitFusionApp2.Tests
{
    /// <summary>
    /// Comprehensive tests for cost calculation methods in PersonalDetails class
    /// </summary>
    [TestClass]
    public class CostCalculationTests
    {
        private PersonalDetails personalDetails;

        /// <summary>
        /// Initialize test setup - create PersonalDetails instance before each test
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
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

        #region Helper Methods

        /// <summary>
        /// Helper method to set membership type radio button
        /// </summary>
        private void SetMembershipType(string membershipType)
        {
            GroupBox grpMemberShipType = (GroupBox)personalDetails.Controls["grpMemberShipType"];
            foreach (Control control in grpMemberShipType.Controls)
            {
                if (control is RadioButton)
                {
                    RadioButton radio = (RadioButton)control;
                    if (radio.Name == membershipType)
                    {
                        radio.Checked = true;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Helper method to set payment method radio button
        /// </summary>
        private void SetPaymentMethod(string paymentMethod)
        {
            GroupBox grpPaymentMethod = (GroupBox)personalDetails.Controls["grpPaymentMethod"];
            foreach (Control control in grpPaymentMethod.Controls)
            {
                if (control is RadioButton)
                {
                    RadioButton radio = (RadioButton)control;
                    if (radio.Name == paymentMethod)
                    {
                        radio.Checked = true;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Helper method to check additional perks
        /// </summary>
        private void CheckAdditionalPerk(string perkName)
        {
            CheckedListBox chkBoxAdditionalPerks = (CheckedListBox)personalDetails.Controls["chkBoxAdditionalPerks"];
            for (int i = 0; i < chkBoxAdditionalPerks.Items.Count; i++)
            {
                string item = chkBoxAdditionalPerks.Items[i].ToString().ToLower();
                if (item.Contains(perkName.ToLower()))
                {
                    chkBoxAdditionalPerks.SetItemChecked(i, true);
                    break;
                }
            }
        }

        /// <summary>
        /// Helper method to uncheck all additional perks
        /// </summary>
        private void ClearAllPerks()
        {
            CheckedListBox chkBoxAdditionalPerks = (CheckedListBox)personalDetails.Controls["chkBoxAdditionalPerks"];
            for (int i = 0; i < chkBoxAdditionalPerks.Items.Count; i++)
            {
                chkBoxAdditionalPerks.SetItemChecked(i, false);
            }
        }

        #endregion

        #region Base Membership Cost Tests

        /// <summary>
        /// Test Peak membership base cost (£40)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_PeakMembership_Returns40()
        {
            // Arrange
            SetMembershipType("rdbPeak");
            SetPaymentMethod("rdbCash");
            ClearAllPerks();

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(40m, result, "Peak membership should cost £40");
        }

        /// <summary>
        /// Test Off-Peak membership base cost (£25)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_OffPeakMembership_Returns25()
        {
            // Arrange
            SetMembershipType("rdbOffPeak");
            SetPaymentMethod("rdbCash");
            ClearAllPerks();

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(25m, result, "Off-Peak membership should cost £25");
        }

        /// <summary>
        /// Test Student membership base cost (£18)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_StudentMembership_Returns18()
        {
            // Arrange
            SetMembershipType("rdbStudent");
            SetPaymentMethod("rdbCash");
            ClearAllPerks();

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(18m, result, "Student membership should cost £18");
        }

        #endregion

        #region Additional Perks Tests

        /// <summary>
        /// Test Peak + Personal Trainer (£40 + £15 = £55)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_PeakWithPersonalTrainer_Returns55()
        {
            // Arrange
            SetMembershipType("rdbPeak");
            SetPaymentMethod("rdbCash");
            ClearAllPerks();
            CheckAdditionalPerk("Personal");

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(55m, result, "Peak + Personal Trainer should cost £55");
        }

        /// <summary>
        /// Test Peak + Spa (£40 + £20 = £60)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_PeakWithSpa_Returns60()
        {
            // Arrange
            SetMembershipType("rdbPeak");
            SetPaymentMethod("rdbCash");
            ClearAllPerks();
            CheckAdditionalPerk("Spa");

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(60m, result, "Peak + Spa should cost £60");
        }

        /// <summary>
        /// Test Peak + Personal Trainer + Spa (£40 + £15 + £20 = £75)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_PeakWithPersonalTrainerAndSpa_Returns75()
        {
            // Arrange
            SetMembershipType("rdbPeak");
            SetPaymentMethod("rdbCash");
            ClearAllPerks();
            CheckAdditionalPerk("Personal");
            CheckAdditionalPerk("Spa");

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(75m, result, "Peak + Personal Trainer + Spa should cost £75");
        }

        /// <summary>
        /// Test with Guest Allocation (+ £10)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_PeakWithGuestAllocation_Returns50()
        {
            // Arrange
            SetMembershipType("rdbPeak");
            SetPaymentMethod("rdbCash");
            ClearAllPerks();
            CheckAdditionalPerk("Guest");

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(50m, result, "Peak + Guest Allocation should cost £50");
        }

        /// <summary>
        /// Test with On-Site Locker (+ £5)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_PeakWithOnSiteLocker_Returns45()
        {
            // Arrange
            SetMembershipType("rdbPeak");
            SetPaymentMethod("rdbCash");
            ClearAllPerks();
            CheckAdditionalPerk("Locker");

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(45m, result, "Peak + On-Site Locker should cost £45");
        }

        /// <summary>
        /// Test with all perks combined (£40 + £15 + £20 + £10 + £5 = £90)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_PeakWithAllPerks_Returns90()
        {
            // Arrange
            SetMembershipType("rdbPeak");
            SetPaymentMethod("rdbCash");
            ClearAllPerks();
            CheckAdditionalPerk("Personal");
            CheckAdditionalPerk("Spa");
            CheckAdditionalPerk("Guest");
            CheckAdditionalPerk("Locker");

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(90m, result, "Peak + All Perks should cost £90");
        }

        #endregion

        #region Direct Debit Discount Tests

        /// <summary>
        /// Test Peak with Direct Debit (£40 × 0.9 = £36)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_PeakWithDirectDebit_Returns36()
        {
            // Arrange
            SetMembershipType("rdbPeak");
            SetPaymentMethod("rdbDirectDebit");
            ClearAllPerks();

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(36m, result, "Peak with Direct Debit should cost £36");
        }

        /// <summary>
        /// Test Off-Peak with Direct Debit (£25 × 0.9 = £22.50)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_OffPeakWithDirectDebit_Returns22Point50()
        {
            // Arrange
            SetMembershipType("rdbOffPeak");
            SetPaymentMethod("rdbDirectDebit");
            ClearAllPerks();

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(22.50m, result, "Off-Peak with Direct Debit should cost £22.50");
        }

        /// <summary>
        /// Test Peak + Perks with Direct Debit ((£40 + £15 + £20) × 0.9 = £67.50)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_PeakWithPerksAndDirectDebit_Returns67Point50()
        {
            // Arrange
            SetMembershipType("rdbPeak");
            SetPaymentMethod("rdbDirectDebit");
            ClearAllPerks();
            CheckAdditionalPerk("Personal");
            CheckAdditionalPerk("Spa");

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(67.50m, result, "Peak + Personal Trainer + Spa with Direct Debit should cost £67.50");
        }

        #endregion

        #region Complex Scenarios Tests

        /// <summary>
        /// Test Student membership with all perks and Direct Debit
        /// ((£18 + £15 + £20 + £10 + £5) × 0.9 = £61.20)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_StudentWithAllPerksAndDirectDebit_Returns61Point20()
        {
            // Arrange
            SetMembershipType("rdbStudent");
            SetPaymentMethod("rdbDirectDebit");
            ClearAllPerks();
            CheckAdditionalPerk("Personal");
            CheckAdditionalPerk("Spa");
            CheckAdditionalPerk("Guest");
            CheckAdditionalPerk("Locker");

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(61.20m, result, "Student with all perks and Direct Debit should cost £61.20");
        }

        /// <summary>
        /// Test Off-Peak with Guest + Locker (£25 + £10 + £5 = £40)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_OffPeakWithGuestAndLocker_Returns40()
        {
            // Arrange
            SetMembershipType("rdbOffPeak");
            SetPaymentMethod("rdbCash");
            ClearAllPerks();
            CheckAdditionalPerk("Guest");
            CheckAdditionalPerk("Locker");

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(40m, result, "Off-Peak with Guest + Locker should cost £40");
        }

        /// <summary>
        /// Test Student with Direct Debit (£18 × 0.9 = £16.20)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_StudentWithDirectDebit_Returns16Point20()
        {
            // Arrange
            SetMembershipType("rdbStudent");
            SetPaymentMethod("rdbDirectDebit");
            ClearAllPerks();

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(16.20m, result, "Student with Direct Debit should cost £16.20");
        }

        /// <summary>
        /// Test Peak with all perks and Direct Debit
        /// ((£40 + £15 + £20 + £10 + £5) × 0.9 = £81)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_PeakWithAllPerksAndDirectDebit_Returns81()
        {
            // Arrange
            SetMembershipType("rdbPeak");
            SetPaymentMethod("rdbDirectDebit");
            ClearAllPerks();
            CheckAdditionalPerk("Personal");
            CheckAdditionalPerk("Spa");
            CheckAdditionalPerk("Guest");
            CheckAdditionalPerk("Locker");

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(81m, result, "Peak with all perks and Direct Debit should cost £81");
        }

        /// <summary>
        /// Test Off-Peak with Personal Trainer and Direct Debit
        /// ((£25 + £15) × 0.9 = £36)
        /// </summary>
        [TestMethod]
        public void CalculateMonthlyCost_OffPeakWithPersonalTrainerAndDirectDebit_Returns36()
        {
            // Arrange
            SetMembershipType("rdbOffPeak");
            SetPaymentMethod("rdbDirectDebit");
            ClearAllPerks();
            CheckAdditionalPerk("Personal");

            // Act
            decimal result = personalDetails.CalculateMonthlyCost();

            // Assert
            Assert.AreEqual(36m, result, "Off-Peak with Personal Trainer and Direct Debit should cost £36");
        }

        #endregion
    }
}
