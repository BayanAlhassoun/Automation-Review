// 🆕 Phase 7: since all tests now share ONE browser,
// they must NOT run at the same time (in parallel), otherwise they'd collide in the same window.
// ⚠️ The original EduShopTest project has  [assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]
//    with a shared static driver — that's exactly the case this line prevents.
[assembly: DoNotParallelize]
