namespace EduShopTest.Data
{
    // TestUser — the data contract.
    // Instead of passing separate strings (easy to mix up their order),
    // we pass one object whose every field has a clear name.
    // (In the full EduShop project TestUser also has firstName / lastName /
    //  confirmPassword for the Register page — here we take what Login needs)
    public class TestUser
    {
        public TestUser() { }

        public TestUser(string email, string password)
        {
            this.email = email;
            this.password = password;
        }

        public string? testCaseId  { get; set; }   // e.g. TC2 — from the Excel column
        public string? email       { get; set; }
        public string? password    { get; set; } 
        public bool    expectError { get; set; }   // should the red error box appear?
    }
}
