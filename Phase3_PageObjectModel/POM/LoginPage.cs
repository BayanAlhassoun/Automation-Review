using OpenQA.Selenium;

namespace EduShopTest.POM
{
    // LoginPage — everything related to the /login page lives here, and ONLY here.
    // If the Angular HTML changes → we fix this file and every test stays untouched.
    public class LoginPage
    {
        private IWebDriver _driver;

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // ── Locators — defined ONCE, private ──────────────────────────────
        // The Angular login form has no id attributes,
        // so we locate by the input/button type (XPath with an attribute)

        
        private By email        = By.XPath("//input[@type='email']");
        private By password     = By.XPath("//input[@type='password']");
        private By submitButton = By.XPath("//button[@type='submit']");
        // The red error box (Bootstrap) → a CSS Selector by class
        private By errorAlert   = By.CssSelector(".alert-danger");

        // ── Public methods describe intent and hide the XPath ─────────────
        public void EnterEmail(string value)
        {
            _driver.FindElement(email).SendKeys(value);
        }

        public void EnterPassword(string value)
        {
            _driver.FindElement(password).SendKeys(value);
        }

        public void ClickSubmitButton()
        {
            _driver.FindElement(submitButton).Click();
        }

        public string GetErrorMessage()
        {
            return _driver.FindElement(errorAlert).Text;
        }
    }
}
