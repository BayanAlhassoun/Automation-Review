using OpenQA.Selenium;
using EduShopTest.Helpers;

namespace EduShopTest.POM
{
    // LoginPage — everything related to the /login page lives here, and ONLY here.
    public class LoginPage
    {
        private IWebDriver _driver;

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // ── Locators — unchanged ──────────────────────────────────────────
        private By email        = By.XPath("//input[@type='email']");
        private By password     = By.XPath("//input[@type='password']");
        private By submitButton = By.XPath("//button[@type='submit']");
        private By errorAlert   = By.CssSelector(".alert-danger");

        // ── 🆕 Phase 6: _driver.FindElement → CommonMethods.WaitAndFindElement
        //    (we changed only this file ... and no test needed to change for this 👌)
        public void EnterEmail(string value)
        {
            IWebElement element = CommonMethods.WaitAndFindElement(email);
            CommonMethods.HighlightElement(element);
            element.SendKeys(value);
        }

        public void EnterPassword(string value)
        {
            IWebElement element = CommonMethods.WaitAndFindElement(password);
            CommonMethods.HighlightElement(element);
            element.SendKeys(value);
        }

        public void ClickSubmitButton()
        {
            IWebElement element = CommonMethods.WaitAndFindElement(submitButton);
            CommonMethods.HighlightElement(element);
            element.Click();
        }

        // Waits until the error box appears (the backend may take a moment to respond)
        public string GetErrorMessage()
        {
            return CommonMethods.WaitAndFindElement(errorAlert).Text;
        }
    }
}
