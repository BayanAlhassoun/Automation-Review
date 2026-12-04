# المرحلة 8 — التقارير (Reporting) ✅ النسخة النهائية

> 📍 تقابل في السلايدات: **Part 8 — Test Reporting** (سلايد 87–90) + **FailTest / Dead Allocations** (سلايد 82، 86)

## المشكلة اللي بنحلها
**No Meaningful Reporting:** لما يفشل تيست، بنشوف سطر Error واحد بالـ Test Explorer. ما في خطوات، ما في صورة، وما في شي نبعته للمدير أو للديفلوبر.

## الفكرة بجملة
كل تيست بيكتب **خطواته ونتيجته** بتقرير HTML واحد، ولو فشل بتنضاف **صورة الشاشة** لحالها.

## شو تغيّر عن المرحلة 7
| الملف | الحالة | ليش |
|---|---|---|
| `Helpers/ReportManager.cs` | 🆕 جديد | `InitReport` + `FailTest` + `FlushReport` |
| `TestMethods/TestAssemblySetup.cs` | ✏️ معدّل | + `InitReport()` بالبداية + `FlushReport()` بالنهاية |
| `TestMethods/Login_TestMethods.cs` | ✏️ معدّل | `CreateTest` + `Log` + `Pass` + `try/catch` مع `FailTest` |
| `Data/GlobalConstants.cs` | ✏️ معدّل | + `ReportPath` |
| `.csproj` | ✏️ معدّل | + باكج `ExtentReports` |

## دورة حياة التقرير
```
[AssemblyInitialize]  →  ReportManager.InitReport()        ← مرة وحدة
   كل تيست           →  Extent.CreateTest("TC1 ...")
                     →  test.Log(Status.Info, "خطوة...")
                     →  test.Pass(...)  أو  ReportManager.FailTest(test, ex)
[AssemblyCleanup]     →  ReportManager.FlushReport()       ← بدونها الملف ما بينكتب!
```

## FailTest — DRY على الـ catch (سلايد 82)
```csharp
// ❌ بدون FailTest — 3 أسطر بتنتسخ بكل catch بكل تيست
catch (Exception ex) {
    test.Fail(ex.Message);
    test.AddScreenCaptureFromPath(CommonMethods.TakeScreenShot());
    throw;
}

// ✅ مع FailTest — سطر واحد، والتعديل بمكان واحد
catch (Exception ex) { ReportManager.FailTest(test, ex); throw; }
```

## `throw` ولا لأ؟
| وين | `throw;`؟ | ليش |
|---|---|---|
| TC1 (تيست عادي) | ✅ آه | عشان يبيّن **Failed** بالـ Test Explorer كمان |
| جوّا لوب الـ DDT | ❌ لا | عشان نكمّل باقي الصفوف — وبالآخر `Assert` واحد على كل الأخطاء |

## Avoid Dead Allocations (سلايد 86)
```csharp
// ❌ Object #1 بينعمل هون... وبينرمى فورًا لما InitReport يعمل Object #2
public static ExtentReports Extent = new ExtentReports();

// ✅ بينعمل مرة وحدة، بالوقت اللي بنحتاجه
public static ExtentReports Extent { get; private set; } = null!;
```

## 📁 وين التقرير؟
بعد ما تشغّل: **`Phase8_Reporting/TestReport/index.html`** ← افتحه بأي متصفح.
- كل تيست بلون (أخضر/أحمر) مع الخطوات بالتوقيت.
- تيست الـ DDT فيه **Node لكل صف بالإكسل** (TC2، TC3، TC4).
- لو في فشل: الصورة جوّا التقرير.

## 🎤 الختام مع الطلاب
1. شغّل كل التيستات ← افتح التقرير.
2. غيّر صف بالإكسل ليفشل ← شغّل ← افتح التقرير وشوف الصورة والرسالة.
3. قارن مع مشروع EduShopTest الأصلي: نفس `ReportManager` و `FailTest` بالضبط.
4. ارجع على المرحلة 1 وقارن: **نفس التيست بالضبط**، بس صار سهل نقرأه، نعدّل عليه، نوسّعه، ونفهم ليش فشل.
