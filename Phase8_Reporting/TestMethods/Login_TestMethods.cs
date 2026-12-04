using AventStack.ExtentReports;
using EduShopTest.AssistantMethods;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.TestMethods
{
    // ════════════════════════════════════════════════════════════════════
    //  PHASE 8 — Reporting  (the final version ✅)
    //  ✅ What changed: every test writes its steps and result to an HTML report
    //     on failure → FailTest logs the error + attaches a screenshot to the report
    //  📁 The report: TestReport/index.html inside the project folder
    // ════════════════════════════════════════════════════════════════════

    [TestClass]
    public class Login_TestMethods
    {
        // Before every test: clear the session (NOT a new browser)
        [TestInitialize]
        public void StartClean()
        {
            CommonMethods.ClearSession();
        }

        // TC1 — Valid customer login
        [TestMethod]
        public void TestValidLoginAsCustomer_TC1()
        {
            var test = ReportManager.Extent.CreateTest(
                "TC1 — Valid Customer Login",
                "Verify that correct customer credentials redirect to the home page.");
            try
            {
                CommonMethods.NavigateToURL(GlobalConstants.loginLink);
                test.Log(Status.Info, "Navigated to login page.");

                TestUser user = new TestUser(GlobalConstants.customerEmail, GlobalConstants.customerPassword);
                Login_AssistantMethods.FillLoginForm(user);
                test.Log(Status.Info, $"Submitted login form as \"{user.email}\".");

                NavbarPage navbar = new NavbarPage(ManageDriver.driver);
                Assert.IsTrue(navbar.IsUserLoggedIn(), "User dropdown should appear after login");
                Assert.IsTrue(CommonMethods.WaitForUrl(GlobalConstants.homePageUrl),
                    $"Expected redirect to {GlobalConstants.homePageUrl} but URL is {ManageDriver.driver.Url}");

                test.Pass("Customer login successful — redirected to home page.");
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                throw;   // so the test also shows as Failed in Test Explorer
            }
        }

        // TC2..TC4 — every invalid scenario from Excel (sheet "Login")
        [TestMethod]
        public void TestInvalidLogin_DDT()
        {
            var test = ReportManager.Extent.CreateTest(
                "DDT — Invalid Login Scenarios",
                "Each row in the Excel sheet 'Login' is one scenario.");

            List<string> failures = new List<string>();

            int row = 1;
            while (true)
            {
                TestUser user = Login_AssistantMethods.ReadLoginDataFromExcel(row);
                if (string.IsNullOrWhiteSpace(user.testCaseId))
                    break;

                // Every Excel row appears as a separate node inside the report
                var node = test.CreateNode($"{user.testCaseId} — email: \"{user.email}\"");
                try
                {
                    CommonMethods.NavigateToURL(GlobalConstants.loginLink);
                    Login_AssistantMethods.FillLoginForm(user);
                    node.Log(Status.Info, "Submitted login form.");

                    if (user.expectError)
                    {
                        string actualError = new LoginPage(ManageDriver.driver).GetErrorMessage();
                        node.Log(Status.Info, $"Error shown: \"{actualError}\"");
                        Assert.IsFalse(string.IsNullOrWhiteSpace(actualError),
                            $"{user.testCaseId}: expected an error message but none was shown");
                    }

                    Assert.IsTrue(ManageDriver.driver.Url.Contains("/login"),
                        $"{user.testCaseId}: user should stay on /login");

                    node.Pass("Login correctly rejected — user stays on /login.");
                }
                catch (Exception ex)
                {
                    // ❗ No throw here: we continue to the next row
                    ReportManager.FailTest(node, ex);
                    failures.Add($"{user.testCaseId}: {ex.Message}");
                }

                row++;
            }

            Assert.AreEqual(0, failures.Count, string.Join(Environment.NewLine, failures));
        }
    }
}
