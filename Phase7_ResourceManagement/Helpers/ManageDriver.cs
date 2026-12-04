using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace EduShopTest.Helpers
{
    // ManageDriver — ONE job: create and close the browser.
    // (Single Responsibility: if browser setup changes, we edit only this file)
    public class ManageDriver
    {
        // The browser that all the code will use
        public static IWebDriver driver = null!;

        // Creates the ChromeDriver.
        // Selenium Manager (Selenium 4.6+) downloads a chromedriver matching your Chrome automatically.
        public static void InitDriver()
        {
            ChromeOptions options = new ChromeOptions();
            // options.AddArgument("--headless=new");   // uncomment to run without showing a window
            driver = new ChromeDriver(options);
        }

        // Opens the browser and maximizes the window
        public static void MaximizeDriver()
        {
            InitDriver();
            driver.Manage().Window.Maximize();
        }

        // Closes the browser and frees its resources
        public static void CloseDriver()
        {
            if (driver != null)
            {
                driver.Quit();
                driver = null!;
            }
        }
    }
}
