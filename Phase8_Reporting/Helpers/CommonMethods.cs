using Bytescout.Spreadsheet;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using EduShopTest.Data;

namespace EduShopTest.Helpers
{
    // CommonMethods — general helper methods that every test uses (DRY).
    // Each method wraps a low-level Selenium / File operation behind a clear name.
    public class CommonMethods
    {
        // ── 1) Navigation ────────────────────────────────────────────────
        public static void NavigateToURL(string url)
        {
            ManageDriver.driver.Navigate().GoToUrl(url);
        }

        // ── Clear the session ──────────────────────────────── 🆕 Phase 7
        // Since the browser is shared now, if TC1 logs in as customer the next test
        // finds the user already logged in! So every test starts by clearing the session:
        // deletes the cookies + localStorage + sessionStorage (where Angular keeps the token).
        public static void ClearSession()
        {
            // localStorage belongs to the site → we must be on the site first
            NavigateToURL(GlobalConstants.baseUrl);
            ManageDriver.driver.Manage().Cookies.DeleteAllCookies();
            ((IJavaScriptExecutor)ManageDriver.driver)
                .ExecuteScript("window.localStorage.clear(); window.sessionStorage.clear();");
        }

        // ── 2) Smart wait for an element ─────────────────────── 🆕 Phase 6
        // Replaces Thread.Sleep forever:
        // checks every 500ms for up to 10 seconds and returns the element as soon as it appears.
        // If the Angular component rendered in 300ms → we wait 300ms only, not 2000.
        public static IWebElement WaitAndFindElement(By by)
        {
            var fluentWait = new DefaultWait<IWebDriver>(ManageDriver.driver)
            {
                Timeout = TimeSpan.FromSeconds(10),
                PollingInterval = TimeSpan.FromMilliseconds(500),
            };

            // While the element is not there yet, ignore the error and try again
            fluentWait.IgnoreExceptionTypes(typeof(NoSuchElementException));

            return fluentWait.Until(d => d.FindElement(by));
        }

        // ── 3) Smart wait for a URL ──────────────────────────── 🆕 Phase 6
        // The same idea for the URL: after login, Angular redirects to "/" — we wait until it happens.
        // Returns true if the URL became the expected one within 10 seconds, false otherwise.
        public static bool WaitForUrl(string expectedUrl)
        {
            var fluentWait = new DefaultWait<IWebDriver>(ManageDriver.driver)
            {
                Timeout = TimeSpan.FromSeconds(10),
                PollingInterval = TimeSpan.FromMilliseconds(500),
            };

            try
            {
                return fluentWait.Until(d => d.Url == expectedUrl);
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        // ── 4) Element highlight (for demo only) ─────────────── 🆕 Phase 6
        // Colors the element pink briefly so the students see what is being clicked.
        // ⚠️ The short pause here is for visualization, not synchronization
        //    (synchronization is WaitAndFindElement's job).
        public static void HighlightElement(IWebElement element)
        {
            if (!GlobalConstants.HighlightElements) return;

            IJavaScriptExecutor js = (IJavaScriptExecutor)ManageDriver.driver;
            js.ExecuteScript("arguments[0].style.background='lightpink'", element);
            Thread.Sleep(300);
            js.ExecuteScript("arguments[0].style.background=''", element);
        }

        // ── 5) Read Excel ──────────────────────────────────── 🆕 Phase 6
        // Moved here from Login_AssistantMethods so any class (Register, Cart...) can use it.
        public static Worksheet ReadExcel(string sheetName)
        {
            Spreadsheet excel = new Spreadsheet();
            excel.LoadFromFile(GlobalConstants.TestDataPath);
            return excel.Workbook.Worksheets.ByName(sheetName);
        }

        // ── 6) Screenshot ───────────────────────────────────── 🆕 Phase 6
        // Saves a picture of the browser with a unique name (GUID) and returns its path.
        public static string TakeScreenShot()
        {
            Directory.CreateDirectory(GlobalConstants.ScreenShotsPath);

            Screenshot screenshot = ((ITakesScreenshot)ManageDriver.driver).GetScreenshot();
            string fullPath = Path.Combine(GlobalConstants.ScreenShotsPath, Guid.NewGuid() + "_image.png");
            screenshot.SaveAsFile(fullPath);

            return fullPath;
        }
    }
}
