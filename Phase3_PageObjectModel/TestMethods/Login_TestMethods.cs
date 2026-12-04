using EduShopTest.AssistantMethods;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.TestMethods
{
    // ════════════════════════════════════════════════════════════════════
    //  PHASE 3 — Page Object Model
    //  ✅ What changed: the test no longer knows any XPath or CSS
    //     the locators moved to LoginPage / NavbarPage
    //     and the steps were combined in Login_AssistantMethods.FillLoginForm
    //  ❌ Still remaining: hardcoded strings (URL + email + password), Thread.Sleep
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
            CommonMethods.NavigateToURL("http://localhost:4200/login");

            Login_AssistantMethods.FillLoginForm("customer@test.com", "Customer123!");

            Thread.Sleep(2000);

            NavbarPage navbar = new NavbarPage(ManageDriver.driver);
            Assert.IsTrue(navbar.IsUserLoggedIn(), "User dropdown should appear after login");
            Assert.AreEqual("http://localhost:4200/", ManageDriver.driver.Url);
        }

        // TC2 — Unregistered email
        [TestMethod]
        public void TestInvalidLogin_UnregisteredEmail_TC2()
        {
            CommonMethods.NavigateToURL("http://localhost:4200/login");

            Login_AssistantMethods.FillLoginForm("notregistered@example.com", "SomePass123!");


            Thread.Sleep(2000);

            LoginPage loginPage = new LoginPage(ManageDriver.driver);
            Assert.IsFalse(string.IsNullOrWhiteSpace(loginPage.GetErrorMessage()), "Expected an error message");
            Assert.IsTrue(ManageDriver.driver.Url.Contains("/login"), "User should stay on /login");
        }
    }
}
