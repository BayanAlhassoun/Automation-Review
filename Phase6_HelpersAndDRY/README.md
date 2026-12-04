# المرحلة 6 — Helpers & DRY

> 📍 تقابل في السلايدات: **Part 6 — Helpers & DRY** (سلايد 79–82)

## المشكلة اللي بنحلها
1. **`Thread.Sleep(2000)`:** دايمًا بيستنى ثانيتين. لو الـ Backend رد بـ 300ms ضيّعنا 1.7 ثانية، ولو أخد 2.1 ثانية التيست بيفشل.
2. **تكرار:** كود فتح الإكسل مكتوب بـ `Login_AssistantMethods`، والـ Register والـ Cart رح يحتاجوه.

## الفكرة بجملة
**Don't Repeat Yourself:** أي كود بيتكرر بينطلع لميثود وحدة بـ `CommonMethods`، وبينستعمل من كل مكان.

## شو تغيّر عن المرحلة 5
| الملف | الحالة | ليش |
|---|---|---|
| `Helpers/CommonMethods.cs` | ✏️ كبر | + `WaitAndFindElement` + `WaitForUrl` + `HighlightElement` + `ReadExcel` + `TakeScreenShot` |
| `POM/LoginPage.cs` | ✏️ معدّل | `_driver.FindElement` ← `CommonMethods.WaitAndFindElement` |
| `POM/NavbarPage.cs` | ✏️ معدّل | نفس الشي |
| `AssistantMethods/Login_AssistantMethods.cs` | ✏️ معدّل | 3 أسطر فتح إكسل ← `CommonMethods.ReadExcel(...)` |
| `TestMethods/Login_TestMethods.cs` | ✏️ معدّل | **انحذف كل `Thread.Sleep`** + صورة شاشة عند الفشل |
| `Data/GlobalConstants.cs` | ✏️ معدّل | + `ScreenShotsPath` + `HighlightElements` |

## CommonMethods: الأدوات
| الميثود | شو بتعمل |
|---|---|
| `NavigateToURL(url)` | فتح رابط (من المرحلة 2) |
| `WaitAndFindElement(by)` | **FluentWait:** بتفحص كل 500ms لمدة أقصاها 10 ثواني، وبترجع العنصر **أول ما يبيّن** |
| `WaitForUrl(url)` | نفس الفكرة بس على الرابط: بتستنى لحتى Angular يحوّل لـ `/` بعد الدخول |
| `HighlightElement(el)` | بتلوّن العنصر زهري لحظة ← للعرض قدام الطلاب (بتنطفي من `GlobalConstants.HighlightElements`) |
| `ReadExcel(sheet)` | بتفتح ملف الإكسل وبترجع الشيت المطلوب |
| `TakeScreenShot()` | بتصوّر المتصفح وبتحفظ الصورة باسم GUID وبترجع المسار |

> نفس الميثودات الموجودة بـ `CommonMethods.cs` بمشروع EduShopTest الأصلي، ومضاف عليها `WaitForUrl`.

## قبل / بعد
```csharp
// ❌ قبل: بالتيست
Login_AssistantMethods.FillLoginForm(user);
Thread.Sleep(2000);                     // دايمًا 2000ms
Assert.AreEqual(GlobalConstants.homePageUrl, ManageDriver.driver.Url);

// ✅ بعد: بيستنى قد ما لازم بالضبط
Login_AssistantMethods.FillLoginForm(user);
Assert.IsTrue(navbar.IsUserLoggedIn());                              // بيستنى الـ dropdown
Assert.IsTrue(CommonMethods.WaitForUrl(GlobalConstants.homePageUrl)); // بيستنى التحويل
```

## 💡 النقطة الأهم بهالمرحلة
عدّلنا `LoginPage.cs` (غيّرنا طريقة إيجاد العناصر بالكامل) و**ما احتجنا نعدّل التيستات عشان هالشي**. هاي فايدة الـ POM اللي بنيناه بالمرحلة 3.

## 🎤 اسأل الطلاب
- شغّل المرحلة 5 والمرحلة 6 وقارن **الوقت** بالـ Test Explorer. ليش 6 أسرع؟
- `WaitAndFindElement` بتتجاهل `NoSuchElementException`. ليش؟ وشو بيصير بعد 10 ثواني؟
- خلي صف بالإكسل يفشل ← وين انحفظت الصورة؟ (`TestReport/ScreenShots`)

## ❌ اللي لسا موجود
كل تيست لسا بيفتح ويسكّر كروم خاص فيه (`[TestInitialize]`) · الصور بتنحفظ بس ما في تقرير بيعرضها

## ⏭️ الخطوة الجاية
متصفح واحد لكل التيستات ← **Resource Management** (المرحلة 7).
