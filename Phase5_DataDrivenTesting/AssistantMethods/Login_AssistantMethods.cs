using Bytescout.Spreadsheet;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.AssistantMethods
{
    // Login_AssistantMethods — combines several POM steps into one meaningful action.
    public class Login_AssistantMethods
    {
        // 🆕 Phase 5: takes a TestUser object instead of separate strings
        public static void FillLoginForm(TestUser user)
        {
            LoginPage loginPage = new LoginPage(ManageDriver.driver);

            loginPage.EnterEmail(user.email ?? "");
            loginPage.EnterPassword(user.password ?? "");
            loginPage.ClickSubmitButton();
        }

        // 🆕 Phase 5: reads one row from Excel and returns it as a TestUser
        // ⚠️ Bytescout counts from 0:  row 0 = headers,  column 0 = first column
        public static TestUser ReadLoginDataFromExcel(int row)//2
        {
            // ❌ Notice: the code that opens the Excel file is written here directly.
            //    Register_AssistantMethods also needs Excel → we'd copy it → solved in Phase 6
            Spreadsheet excel = new Spreadsheet();
            excel.LoadFromFile(GlobalConstants.TestDataPath);
            Worksheet worksheet = excel.Workbook.Worksheets.ByName(GlobalConstants.LoginSheet);

            TestUser user = new TestUser();
            // Convert.ToString turns an empty cell (null) into "" without an error
            user.testCaseId  = Convert.ToString(worksheet.Cell(row, 0).Value);//2,0
            user.email       = Convert.ToString(worksheet.Cell(row, 1).Value);//2,1
            user.password    = Convert.ToString(worksheet.Cell(row, 2).Value);
            user.expectError = Convert.ToString(worksheet.Cell(row, 3).Value) == "Yes";

            return user;
        }
    }
}
