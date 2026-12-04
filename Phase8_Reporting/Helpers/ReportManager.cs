using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Configuration;
using EduShopTest.Data;

namespace EduShopTest.Helpers
{
    // ReportManager — ONE job: the HTML report.
    // Lifecycle (from TestAssemblySetup):
    //   1) InitReport()  once before all tests
    //   2) every test → Extent.CreateTest(...) + Log / Pass / FailTest
    //   3) FlushReport() once at the end → writes the file to disk
    public static class ReportManager
    {
        // Avoid Dead Allocations:
        // we do NOT write "= new ExtentReports()" here, because InitReport would replace it right away
        // (two objects, one of them wasted). null! tells the compiler: "it will definitely be assigned before use".
        public static ExtentReports Extent { get; private set; } = null!;

        public static void InitReport()
        {
            Directory.CreateDirectory(GlobalConstants.ReportPath);
            Directory.CreateDirectory(GlobalConstants.ScreenShotsPath);

            // ExtentReports 4.x takes a folder and creates index.html inside it
            var htmlReporter = new ExtentHtmlReporter(GlobalConstants.ReportPath + Path.DirectorySeparatorChar);
            htmlReporter.Config.DocumentTitle = "EduShop Login — Test Report";
            htmlReporter.Config.ReportName    = "EduShop Login Automated Test Results";
            htmlReporter.Config.Theme         = Theme.Dark;

            Extent = new ExtentReports();   // ← allocated exactly once
            Extent.AttachReporter(htmlReporter);
        }

        // DRY: instead of repeating these lines in every catch block
        // logs the error + attaches a screenshot at the moment of failure
        public static void FailTest(ExtentTest test, Exception ex)
        {
            test.Fail(ex.Message);
            test.AddScreenCaptureFromPath(CommonMethods.TakeScreenShot());
        }

        // Writes all the results to the HTML file
        public static void FlushReport()
        {
            Extent?.Flush();
        }
    }
}
