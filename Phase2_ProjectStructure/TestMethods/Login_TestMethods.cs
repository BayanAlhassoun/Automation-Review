using OpenQA.Selenium;
using EduShopTest.Helpers;

namespace EduShopTest.TestMethods
{
    // ════════════════════════════════════════════════════════════════════
    //  PHASE 2 — Project Structure
    //  ✅ What changed: opening/closing the browser moved to ManageDriver
    //                   and navigation moved to CommonMethods
    //  ✅ [TestCleanup] guarantees the browser closes even if the test fails
    //  ❌ Still remaining: locators in the test, hardcoded data, Thread.Sleep
    // ════════════════════════════════════════════════════════════════════

    [TestClass]
    public class Login_TestMethods
    {
        // Runs before EVERY test → opens a browser
        [TestInitialize]
        public void Setup()
        {
            ManageDriver.MaximizeDriver();
        }

        // Runs after EVERY test → closes the browser (even if the test failed ✅)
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

            // ❌ The locators are still inside the test (solved in Phase 3)
            ManageDriver.driver.FindElement(By.XPath("//input[@type='email']")).SendKeys("customer@test.com");
            ManageDriver.driver.FindElement(By.XPath("//input[@type='password']")).SendKeys("Customer123!");
            ManageDriver.driver.FindElement(By.XPath("//button[@type='submit']")).Click();

            Thread.Sleep(2000);

            Assert.AreEqual("http://localhost:4200/", ManageDriver.driver.Url);
        }

        // TC2 — Unregistered email
        [TestMethod]
        public void TestInvalidLogin_UnregisteredEmail_TC2()
        {
            CommonMethods.NavigateToURL("http://localhost:4200/login");

            ManageDriver.driver.FindElement(By.XPath("//input[@type='email']")).SendKeys("notregistered@example.com");
            ManageDriver.driver.FindElement(By.XPath("//input[@type='password']")).SendKeys("SomePass123!");
            ManageDriver.driver.FindElement(By.XPath("//button[@type='submit']")).Click();

            Thread.Sleep(2000);

            string error = ManageDriver.driver.FindElement(By.CssSelector(".alert-danger")).Text;
            Assert.IsFalse(string.IsNullOrWhiteSpace(error), "Expected an error message");
            Assert.IsTrue(ManageDriver.driver.Url.Contains("/login"), "User should stay on /login");
        }
    }
}
