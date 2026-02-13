using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using fitFusionApp2.Models;

namespace fitFusionApp2.Tests
{
    /// <summary>
    /// Tests to verify all global constants in GlobalVariables class
    /// </summary>
    [TestClass]
    public class GlobalVariablesTests
    {
        #region Age Constants Tests

        /// <summary>
        /// Test that minimum age constant is set to 16
        /// </summary>
        [TestMethod]
        public void GlobalVariables_MinAge_Equals16()
        {
            // Assert
            Assert.AreEqual(16, GlobalVariables.minAge, "Minimum age should be 16");
        }

        /// <summary>
        /// Test that maximum age constant is set to 100
        /// </summary>
        [TestMethod]
        public void GlobalVariables_MaxAge_Equals100()
        {
            // Assert
            Assert.AreEqual(100, GlobalVariables.maxAge, "Maximum age should be 100");
        }

        #endregion

        #region Membership Cost Constants Tests

        /// <summary>
        /// Test that Peak membership cost is £40
        /// </summary>
        [TestMethod]
        public void GlobalVariables_CostPeak_Equals40()
        {
            // Assert
            Assert.AreEqual(40m, GlobalVariables.costPeak, "Peak membership cost should be £40");
        }

        /// <summary>
        /// Test that Off-Peak membership cost is £25
        /// </summary>
        [TestMethod]
        public void GlobalVariables_CostOffPeak_Equals25()
        {
            // Assert
            Assert.AreEqual(25m, GlobalVariables.costOffPeak, "Off-Peak membership cost should be £25");
        }

        /// <summary>
        /// Test that Student membership cost is £18
        /// </summary>
        [TestMethod]
        public void GlobalVariables_CostStudent_Equals18()
        {
            // Assert
            Assert.AreEqual(18m, GlobalVariables.costStudent, "Student membership cost should be £18");
        }

        #endregion

        #region Additional Perks Cost Constants Tests

        /// <summary>
        /// Test that Personal Trainer cost is £15
        /// </summary>
        [TestMethod]
        public void GlobalVariables_PersonalTrainer_Equals15()
        {
            // Assert
            Assert.AreEqual(15m, GlobalVariables.personalTrainer, "Personal Trainer cost should be £15");
        }

        /// <summary>
        /// Test that Spa cost is £20
        /// </summary>
        [TestMethod]
        public void GlobalVariables_Spa_Equals20()
        {
            // Assert
            Assert.AreEqual(20m, GlobalVariables.spa, "Spa cost should be £20");
        }

        /// <summary>
        /// Test that Guest Allocation cost is £10
        /// </summary>
        [TestMethod]
        public void GlobalVariables_GuestAllocation_Equals10()
        {
            // Assert
            Assert.AreEqual(10m, GlobalVariables.guestAllocation, "Guest Allocation cost should be £10");
        }

        /// <summary>
        /// Test that On-Site Locker cost is £5
        /// </summary>
        [TestMethod]
        public void GlobalVariables_OnSiteLocker_Equals5()
        {
            // Assert
            Assert.AreEqual(5m, GlobalVariables.onSiteLocker, "On-Site Locker cost should be £5");
        }

        #endregion

        #region Discount Constants Tests

        /// <summary>
        /// Test that Direct Debit discount is 0.9 (10% discount)
        /// </summary>
        [TestMethod]
        public void GlobalVariables_DirectDebitDiscount_Equals0Point9()
        {
            // Assert
            Assert.AreEqual(0.9m, GlobalVariables.directDebitDiscount, "Direct Debit discount should be 0.9 (10% off)");
        }

        #endregion

        #region Additional Tests for Validation

        /// <summary>
        /// Test that all membership costs are positive values
        /// </summary>
        [TestMethod]
        public void GlobalVariables_AllMembershipCosts_ArePositive()
        {
            // Assert
            Assert.IsTrue(GlobalVariables.costPeak > 0, "Peak cost should be positive");
            Assert.IsTrue(GlobalVariables.costOffPeak > 0, "Off-Peak cost should be positive");
            Assert.IsTrue(GlobalVariables.costStudent > 0, "Student cost should be positive");
        }

        /// <summary>
        /// Test that all perk costs are positive values
        /// </summary>
        [TestMethod]
        public void GlobalVariables_AllPerkCosts_ArePositive()
        {
            // Assert
            Assert.IsTrue(GlobalVariables.personalTrainer > 0, "Personal Trainer cost should be positive");
            Assert.IsTrue(GlobalVariables.spa > 0, "Spa cost should be positive");
            Assert.IsTrue(GlobalVariables.guestAllocation > 0, "Guest Allocation cost should be positive");
            Assert.IsTrue(GlobalVariables.onSiteLocker > 0, "On-Site Locker cost should be positive");
        }

        /// <summary>
        /// Test that discount is between 0 and 1
        /// </summary>
        [TestMethod]
        public void GlobalVariables_DirectDebitDiscount_IsBetween0And1()
        {
            // Assert
            Assert.IsTrue(GlobalVariables.directDebitDiscount > 0 && GlobalVariables.directDebitDiscount < 1, 
                "Direct Debit discount should be between 0 and 1");
        }

        /// <summary>
        /// Test that age limits are logical (min < max)
        /// </summary>
        [TestMethod]
        public void GlobalVariables_AgeLimits_AreLogical()
        {
            // Assert
            Assert.IsTrue(GlobalVariables.minAge < GlobalVariables.maxAge, 
                "Minimum age should be less than maximum age");
            Assert.IsTrue(GlobalVariables.minAge > 0, "Minimum age should be positive");
        }

        /// <summary>
        /// Test that Peak membership is the most expensive
        /// </summary>
        [TestMethod]
        public void GlobalVariables_PeakMembership_IsMostExpensive()
        {
            // Assert
            Assert.IsTrue(GlobalVariables.costPeak > GlobalVariables.costOffPeak, 
                "Peak should cost more than Off-Peak");
            Assert.IsTrue(GlobalVariables.costPeak > GlobalVariables.costStudent, 
                "Peak should cost more than Student");
        }

        /// <summary>
        /// Test that Student membership is the least expensive
        /// </summary>
        [TestMethod]
        public void GlobalVariables_StudentMembership_IsLeastExpensive()
        {
            // Assert
            Assert.IsTrue(GlobalVariables.costStudent < GlobalVariables.costOffPeak, 
                "Student should cost less than Off-Peak");
            Assert.IsTrue(GlobalVariables.costStudent < GlobalVariables.costPeak, 
                "Student should cost less than Peak");
        }

        #endregion
    }
}
