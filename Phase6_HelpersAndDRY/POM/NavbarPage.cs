using OpenQA.Selenium;
using EduShopTest.Helpers;

namespace EduShopTest.POM
{
    // NavbarPage — the navigation bar that appears on every page.
    public class NavbarPage
    {
        private IWebDriver _driver;

        public NavbarPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // The dropdown that shows the user's name — appears ONLY after login
        private By userDropdown = By.CssSelector(".dropdown-toggle");

        // 🆕 Phase 6: waits until the dropdown appears (instead of Thread.Sleep in the test)
        public bool IsUserLoggedIn()
        {
            return CommonMethods.WaitAndFindElement(userDropdown).Displayed;
        }
    }
}
