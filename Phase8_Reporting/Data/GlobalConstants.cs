namespace EduShopTest.Data
{
    // GlobalConstants — One Source of Truth.
    // Any value used in more than one place lives here: define once, change once.
    public class GlobalConstants
    {
        // ── URLs ─────────────────────────────────────────────────────────
        public static readonly string baseUrl     = "http://localhost:4200";
        public static readonly string loginLink   = "http://localhost:4200/login";
        // The home page URL with the trailing slash — what we expect after a successful login
        public static readonly string homePageUrl = "http://localhost:4200/";

        // ── Seeded Credentials (created by the backend DataSeeder on startup) ──
        public static readonly string customerEmail    = "customer@test.com";
        public static readonly string customerPassword = "Customer123!";

        // (unregisteredEmail / anyPassword moved to the Excel file in Phase 5
        //  along with the other invalid scenarios)

        // ── File Paths ───────────────────────────────────────── 🆕 Phase 5
        // The project folder, computed automatically (no C:\Users\... path to edit by hand).
        // When the test runs, the code is in bin\Debug\net8.0 → we go up 3 levels.
        public static readonly string ProjectDir =
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));

        // The Excel file containing the data scenarios
        public static readonly string TestDataPath =
            Path.Combine(ProjectDir, "TestData", "EduShopTestData.xlsx");

        // The sheet name inside the Excel file
        public const string LoginSheet = "Login";

        // 🆕 Phase 8: the HTML report folder (ExtentReports 4 creates index.html inside it)
        public static readonly string ReportPath =
            Path.Combine(ProjectDir, "TestReport");

        // 🆕 Phase 6: where failure screenshots are saved
        public static readonly string ScreenShotsPath =
            Path.Combine(ProjectDir, "TestReport", "ScreenShots");

        // ── Settings ───────────────────────────────────────── 🆕 Phase 6
        // Highlight each element before using it (handy when demoing in front of the students)
        public static readonly bool HighlightElements = true;
    }
}
