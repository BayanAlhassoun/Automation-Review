using EduShopTest.Helpers;

namespace EduShopTest.TestMethods
{
    // TestAssemblySetup — owns the lifecycle of the whole run.
    //   [AssemblyInitialize] runs ONCE before the first test in the whole project
    //   [AssemblyCleanup]    runs ONCE after the last test in the whole project
    [TestClass]
    public class TestAssemblySetup
    {
        [AssemblyInitialize]
        public static void AssemblyInit(TestContext context)
        {
            ManageDriver.MaximizeDriver();
            ReportManager.InitReport();      // 🆕 Phase 8
        }

        [AssemblyCleanup]
        public static void AssemblyCleanup()
        {
            ManageDriver.CloseDriver();
            ReportManager.FlushReport();     // 🆕 Phase 8 — without it the report is never written!
        }
    }
}
