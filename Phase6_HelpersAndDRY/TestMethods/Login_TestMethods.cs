using EduShopTest.AssistantMethods;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.TestMethods
{
    // ════════════════════════════════════════════════════════════════════
    //  PHASE 6 — Helpers & DRY
    //  ✅ What changed: no Thread.Sleep anymore — the POM waits on its own (FluentWait)
    //     reading Excel and taking screenshots each live in one place: CommonMethods
    //  ✅ On failure in the DDT we take a screenshot and attach its path to the error
    //  ❌ Still remaining: every test opens its own browser → Phase 7
    //                      no HTML report → Phase 8
    // ════════════════════════════════════════════════════════════════════

    [TestClass]
    public class Login_TestMethods
    {
        [TestInitialize]
        public void Setup()
        {
            ManageDriver.MaximizeDriver();
        }

        [TestCleanup]
        public void Cleanup()
        {
            ManageDriver.CloseDriver();
        }

        // TC1 — Valid customer login
        [TestMethod]
        public void TestValidLoginAsCustomer_TC1()
        {
            CommonMethods.NavigateToURL(GlobalConstants.loginLink);

            TestUser user = new TestUser(GlobalConstants.customerEmail, GlobalConstants.customerPassword);
            Login_AssistantMethods.FillLoginForm(user);

            // ✅ No Thread.Sleep: IsUserLoggedIn waits for the dropdown, WaitForUrl waits for the redirect
            NavbarPage navbar = new NavbarPage(ManageDriver.driver);
            Assert.IsTrue(navbar.IsUserLoggedIn(), "User dropdown should appear after login");
            Assert.IsTrue(CommonMethods.WaitForUrl(GlobalConstants.homePageUrl),
                $"Expected redirect to {GlobalConstants.homePageUrl} but URL is {ManageDriver.driver.Url}");
        }

        // TC2..TC4 — every invalid scenario from Excel (sheet "Login")
        [TestMethod]
        public void TestInvalidLogin_DDT()
        {
            List<string> failures = new List<string>();

            int row = 1;
            while (true)
            {
                TestUser user = Login_AssistantMethods.ReadLoginDataFromExcel(row);
                if (string.IsNullOrWhiteSpace(user.testCaseId))
                    break;

                try
                {
                    CommonMethods.NavigateToURL(GlobalConstants.loginLink);
                    Login_AssistantMethods.FillLoginForm(user);

                    if (user.expectError)
                    {
                        // ✅ No Thread.Sleep: GetErrorMessage waits until the message appears
                        string actualError = new LoginPage(ManageDriver.driver).GetErrorMessage();
                        Assert.IsFalse(string.IsNullOrWhiteSpace(actualError),
                            $"{user.testCaseId}: expected an error message but none was shown");
                    }

                    Assert.IsTrue(ManageDriver.driver.Url.Contains("/login"),
                        $"{user.testCaseId}: user should stay on /login");
                }
                catch (Exception ex)
                {
                    // 🆕 Phase 6: a screenshot at the moment of failure
                    string screenshot = CommonMethods.TakeScreenShot();
                    failures.Add($"{user.testCaseId}: {ex.Message} | Screenshot: {screenshot}");
                }

                row++;
            }

            Assert.AreEqual(0, failures.Count, string.Join(Environment.NewLine, failures));
        }
    }
}
