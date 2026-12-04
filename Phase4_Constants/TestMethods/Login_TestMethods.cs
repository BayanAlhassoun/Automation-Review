using EduShopTest.AssistantMethods;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.TestMethods
{
    // ════════════════════════════════════════════════════════════════════
    //  PHASE 4 — Constants
    //  ✅ What changed: no "magic strings" in the test anymore
    //     every URL / email / password comes from GlobalConstants
    //  ❌ Still remaining: each scenario needs its own method (copy-paste) → Phase 5
    //                      Thread.Sleep → Phase 6
    // ════════════════════════════════════════════════════════════════════

    [TestClass]
    public class Login_TestMethods
    {
        [TestInitialize]
        public void Setup()
        {
            ManageDriver.MaximizeDriver();
        }

        [TestCleanup]
        public void Cleanup()
        {
            ManageDriver.CloseDriver();
        }

        // TC1 — Valid customer login
        [TestMethod]
        public void TestValidLoginAsCustomer_TC1()
        {
            CommonMethods.NavigateToURL(GlobalConstants.loginLink);

            Login_AssistantMethods.FillLoginForm(GlobalConstants.customerEmail, GlobalConstants.customerPassword);

            Thread.Sleep(2000);

            NavbarPage navbar = new NavbarPage(ManageDriver.driver);
            Assert.IsTrue(navbar.IsUserLoggedIn(), "User dropdown should appear after login");
            Assert.AreEqual(GlobalConstants.homePageUrl, ManageDriver.driver.Url);
        }

        // TC2 — Unregistered email
        [TestMethod]
        public void TestInvalidLogin_UnregisteredEmail_TC2()
        {
            CommonMethods.NavigateToURL(GlobalConstants.loginLink);

            Login_AssistantMethods.FillLoginForm(GlobalConstants.unregisteredEmail, GlobalConstants.anyPassword);

            Thread.Sleep(2000);

            LoginPage loginPage = new LoginPage(ManageDriver.driver);
            Assert.IsFalse(string.IsNullOrWhiteSpace(loginPage.GetErrorMessage()), "Expected an error message");
            Assert.IsTrue(ManageDriver.driver.Url.Contains("/login"), "User should stay on /login");
        }
    }
}
