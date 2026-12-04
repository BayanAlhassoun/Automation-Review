# المرحلة 2 — هيكلة المشروع (Project Structure)

> 📍 تقابل في السلايدات: **Part 2 — Single Responsibility** (سلايد 62–65)

## المشكلة اللي بنحلها
بالمرحلة 1 ميثود وحدة بتعمل **كل شي**: بتفتح المتصفح، بتلاقي العناصر، بتستنى، بتعمل Assert، وبتسكّر. ولو فشلت، المتصفح بيضل مفتوح.

## الفكرة بجملة
> "A class should have one, and only one, reason to change."
كل فولدر وكل كلاس إله **شغلة وحدة**.

## شو تغيّر عن المرحلة 1
| الملف | الحالة | ليش |
|---|---|---|
| `LoginTests.cs` | 🗑️ انحذف | انتقل لـ `TestMethods/Login_TestMethods.cs` |
| `Helpers/ManageDriver.cs` | 🆕 جديد | فتح/تسكير المتصفح بمكان واحد |
| `Helpers/CommonMethods.cs` | 🆕 جديد | `NavigateToURL` — رح يكبر بالمرحلة 6 |
| `TestMethods/Login_TestMethods.cs` | 🆕 جديد | التيستات صارت هون |

## الهيكلة بهالمرحلة: فولدرين بس
```
Helpers/       ← المتصفح (ManageDriver) + الأدوات العامة (CommonMethods)
TestMethods/   ← سيناريو التيست + Assert
```
> 📌 **قاعدة:** ما بنعمل فولدر إلا لما نحتاجه. باقي الفولدرات بتنضاف مع المرحلة اللي بتستعملهم:
> `POM/` و `AssistantMethods/` بالمرحلة 3 · `Data/` بالمرحلة 4 · `TestData/` بالمرحلة 5

## قبل / بعد
```csharp
// ❌ قبل (المرحلة 1) — جوّا كل تيست
IWebDriver driver = new ChromeDriver();
...
driver.Quit();   // ما بيوصله لو فشل الـ Assert

// ✅ بعد (المرحلة 2) — مرة وحدة بالكلاس
[TestInitialize] public void Setup()   => ManageDriver.MaximizeDriver();
[TestCleanup]    public void Cleanup() => ManageDriver.CloseDriver();   // بيشتغل حتى لو فشل التيست
```

## 🎤 اسأل الطلاب
- شو الفرق بين `[TestInitialize]` و `[TestCleanup]`؟ متى بيشتغل كل واحد؟
- خلي TC1 يفشل عمدًا: هل المتصفح سكّر هالمرة؟ (آه ✅ — قارن مع المرحلة 1)
- لسا في XPath و CSS جوّا التيست. وين المكان الصح إلهم حسب الجدول فوق؟

## ❌ اللي لسا موجود
Locators جوّا التيست · بيانات Hardcoded · `Thread.Sleep` · متصفح لكل تيست · ما في تقرير

## ⏭️ الخطوة الجاية
نطلّع الـ Locators من التيست ← **Page Object Model** (المرحلة 3).
