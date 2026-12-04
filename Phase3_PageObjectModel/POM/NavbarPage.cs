using OpenQA.Selenium;

namespace EduShopTest.POM
{
    // NavbarPage — the navigation bar that appears on every page.
    // (In the full EduShop project it also contains Cart, Orders, Logout...;
    //  here we only take what the Login example needs)
    public class NavbarPage
    {
        private IWebDriver _driver;

        public NavbarPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // The dropdown that shows the user's name — appears ONLY after login
        private By userDropdown = By.CssSelector(".dropdown-toggle");

        public bool IsUserLoggedIn()
        {
            return _driver.FindElement(userDropdown).Displayed;
        }
    }
}
