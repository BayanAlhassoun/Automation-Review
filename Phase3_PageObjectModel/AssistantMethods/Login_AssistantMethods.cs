using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.AssistantMethods
{
    // Login_AssistantMethods — combines several POM steps into one meaningful action.
    // The test says "fill the login form" instead of 3 separate lines.
    public class Login_AssistantMethods
    {
        public static void FillLoginForm(string email, string password)
        {
            LoginPage loginPage = new LoginPage(ManageDriver.driver);

            loginPage.EnterEmail(email);
            loginPage.EnterPassword(password);
            loginPage.ClickSubmitButton();
        }
    }
}
