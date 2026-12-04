using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace EduShopTest
{
    // ════════════════════════════════════════════════════════════════════
    //  PHASE 1 — The Naive Test
    //  The test works 100% ... but it hides problems we'll solve one by one.
    //  Search for the word "PROBLEM" to see every problem in the code.
    //  ⚠️ Before running: EduShop must be running (Angular on 4200 + Backend)
    // ════════════════════════════════════════════════════════════════════

    [TestClass]
    public class LoginTests
    {
        // TC1 — Valid customer login → should redirect to the home page
        // Step 1: Create a WebDriver instance (open the browser)
        // Step 2: Navigate to the login page
        // Steps 3 + 4: Locate element + perform action
        // Steps 5 + 6: Expected result + comparison
        // Step 7: Close the browser

        [TestMethod]
        public void TestValidLoginAsCustomer_TC1()
        {
            // Step 1: Create a WebDriver instance (open the browser)
            // ❌ PROBLEM #4 (No Shared Browser): every test opens its own browser
            IWebDriver driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

            // Step 2: Navigate to the login page
            // ❌ PROBLEM #1 (Hardcoded Data): the URL is written inside the test
            driver.Navigate().GoToUrl("http://localhost:4200/login");
            Thread.Sleep(5000);
            // Steps 3 + 4: Locate element + perform action
            // The Angular form has no ids → we use XPath with the type attribute
            // ❌ PROBLEM #2 (Duplicated Locators): this XPath will be copied into every test
            // ❌ PROBLEM #1 also: the email and password are hardcoded
            driver.FindElement(By.XPath("//input[@type='email']")).SendKeys("customer@test.com");
            driver.FindElement(By.XPath("//input[@type='password']")).SendKeys("Customer123!");
            driver.FindElement(By.XPath("//button[@type='submit']")).Click();

            // ❌ PROBLEM #3 (Rigid Fixed Wait): always waits 2 seconds
            //    even if the backend answered in 300ms ... and fails if it took 2.1 seconds
            Thread.Sleep(2000);

            string expectedURL = "http://localhost:4200/";
            // Steps 5 + 6: Expected result + comparison
            Assert.AreEqual(expectedURL, driver.Url);

            // Step 8: Close the browser
            // ⚠️ Hidden problem: if the Assert above fails, this line never runs
            //    and the browser stays open in memory (zombie browser)
            driver.Quit();

            // ❌ PROBLEM #5 (No Meaningful Reporting): on failure we only get one error line
            //    no screenshot, no step log, no HTML report
        }

        // TC2 — Login with an unregistered email → error alert + stays on /login
        // 👀 Notice: this test is almost a copy-paste of TC1!
        [TestMethod]
        public void TestInvalidLogin_UnregisteredEmail_TC2()
        {
            IWebDriver driver = new ChromeDriver();                                   // ❌ #4 a second browser
            driver.Manage().Window.Maximize();

            driver.Navigate().GoToUrl("http://localhost:4200/login");                 // ❌ #1 the same URL again

            driver.FindElement(By.XPath("//input[@type='email']")).SendKeys("notregistered@example.com"); // ❌ #2
            driver.FindElement(By.XPath("//input[@type='password']")).SendKeys("SomePass123!");
            driver.FindElement(By.XPath("//button[@type='submit']")).Click();

            Thread.Sleep(2000);                                                       // ❌ #3

            // The red error box (Bootstrap class alert-danger)
            string error = driver.FindElement(By.CssSelector(".alert-danger")).Text;
            Assert.IsFalse(string.IsNullOrWhiteSpace(error), "Expected an error message");
            Assert.IsTrue(driver.Url.Contains("/login"), "User should stay on /login");

            driver.Quit();
        }
    }
}
