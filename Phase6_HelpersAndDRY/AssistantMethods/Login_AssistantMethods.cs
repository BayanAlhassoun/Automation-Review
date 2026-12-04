using Bytescout.Spreadsheet;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.AssistantMethods
{
    // Login_AssistantMethods — combines several POM steps into one meaningful action.
    public class Login_AssistantMethods
    {
        public static void FillLoginForm(TestUser user)
        {
            LoginPage loginPage = new LoginPage(ManageDriver.driver);

            loginPage.EnterEmail(user.email ?? "");
            loginPage.EnterPassword(user.password ?? "");
            loginPage.ClickSubmitButton();
        }

        // Reads one row from Excel and returns it as a TestUser
        // ⚠️ Bytescout counts from 0:  row 0 = headers,  column 0 = first column
        public static TestUser ReadLoginDataFromExcel(int row)//1
        {
            // 🆕 Phase 6: one line instead of 3 — the Excel-opening code moved to CommonMethods
            Worksheet worksheet = CommonMethods.ReadExcel(GlobalConstants.LoginSheet);

            TestUser user = new TestUser();
            user.testCaseId  = Convert.ToString(worksheet.Cell(row, 0).Value);
            user.email       = Convert.ToString(worksheet.Cell(row, 1).Value);
            user.password    = Convert.ToString(worksheet.Cell(row, 2).Value);
            user.expectError = Convert.ToString(worksheet.Cell(row, 3).Value) == "Yes";

            return user;
        }
    }
}
