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

        // ── Invalid Test Data ────────────────────────────────────────────
        public static readonly string unregisteredEmail = "notregistered@example.com";
        public static readonly string anyPassword       = "SomePass123!";
    }
}
