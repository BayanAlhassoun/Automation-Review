namespace EduShopTest.Helpers
{
    // CommonMethods — general helper methods that every test uses.
    // It starts small here and grows in Phase 6.
    public class CommonMethods
    {
        // Wraps driver.Navigate().GoToUrl() — if navigation ever changes, we change it here only
        public static void NavigateToURL(string url)
        {
            ManageDriver.driver.Navigate().GoToUrl(url);
        }
    }
}
