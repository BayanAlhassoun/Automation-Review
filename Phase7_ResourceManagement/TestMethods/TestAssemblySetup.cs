using EduShopTest.Helpers;

namespace EduShopTest.TestMethods
{
    // TestAssemblySetup — owns the lifecycle of the whole run.
    //   [AssemblyInitialize] runs ONCE before the first test in the whole project
    //   [AssemblyCleanup]    runs ONCE after the last test in the whole project
    // Result: one browser for all tests (Login, Register, Home, Cart...), whatever their number.
    [TestClass]
    public class TestAssemblySetup
    {
        [AssemblyInitialize]
        public static void AssemblyInit(TestContext context)
        {
            ManageDriver.MaximizeDriver();
        }

        [AssemblyCleanup]
        public static void AssemblyCleanup()
        {
            ManageDriver.CloseDriver();
        }
    }
}
