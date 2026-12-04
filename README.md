# مراجعة Selenium Automation على EduShop: مثال واحد، 8 مراحل

مشروع مراجعة جاهز للشرح على **EduShop** نفسه. **مثال واحد فقط** (صفحة Login)، وبكل مرحلة **بنحل مشكلة وحدة** من مشاكل الكود الأول، بنفس ترتيب السلايدات (Part 1 → Part 8).
كل مرحلة **مشروع كامل مستقل وبيشتغل**، فبتقدر تفتح أي مرحلة وتشغّلها وتقارنها مع اللي قبلها بدون ما تكتب ولا سطر قدام الطلاب.

---

## 🎯 شو بنفحص
صفحة **`http://localhost:4200/login`** بـ EduShop، بالحسابات اللي بيعملها الـ **DataSeeder** لما يشتغل الـ Backend:

| الإيميل | الباسورد | النتيجة المتوقعة |
|---|---|---|
| `customer@test.com` | `Customer123!` | ✅ بيتحوّل لـ `http://localhost:4200/` وبيبيّن اسم اليوزر بالـ Navbar |
| `notregistered@example.com` | أي شي | ❌ رسالة حمرا `.alert-danger` + بيضل على `/login` |
| `customer@test.com` | باسورد غلط | ❌ رسالة حمرا + بيضل على `/login` |
| *(فاضي)* | أي شي | ❌ المتصفح بيمنع الإرسال + بيضل على `/login` |

هدول نفس TC1 لـ TC4 بـ `Login_TestMethods.cs` بمشروع EduShopTest الأصلي، بس هون بنبنيهم خطوة بخطوة.

---

## 🗺️ خريطة المراحل

| المرحلة | الفولدر | المشكلة اللي بتنحل | السلايدات |
|---|---|---|---|
| **1** | `Phase1_NaiveTest` | — نكتب التيست ونكتشف 5 مشاكل | 59–61 |
| **2** | `Phase2_ProjectStructure` | كل شي بميثود وحدة + المتصفح بيضل مفتوح لو فشل | 62–65 |
| **3** | `Phase3_PageObjectModel` | ❷ Locators منسوخة بكل تيست | 66–69 |
| **4** | `Phase4_Constants` | ❶ روابط ويوزرات مكتوبة جوّا التيست | 70–73 |
| **5** | `Phase5_DataDrivenTesting` | ❶ ميثود منسوخة لكل سيناريو ← Excel | 74–78 |
| **6** | `Phase6_HelpersAndDRY` | ❸ `Thread.Sleep` + كود مكرر | 79–82 |
| **7** | `Phase7_ResourceManagement` | ❹ متصفح جديد لكل تيست | 83–86 |
| **8** | `Phase8_Reporting` | ❺ ما في تقرير ولا صور | 87–90 |

### 📁 الفولدرات: كل فولدر بيبيّن بالمرحلة اللي بنحتاجه فيها

| المرحلة | الفولدرات الجديدة | الملفات الجديدة |
|---|---|---|
| 1 | — | `LoginTests.cs` |
| 2 | `Helpers/` · `TestMethods/` | `ManageDriver` · `CommonMethods` · `Login_TestMethods` |
| 3 | `POM/` · `AssistantMethods/` | `LoginPage` · `NavbarPage` · `Login_AssistantMethods` |
| 4 | `Data/` | `GlobalConstants` |
| 5 | `TestData/` | `TestUser` · `EduShopTestData.xlsx` |
| 6 | — | *(CommonMethods بيكبر)* |
| 7 | — | `TestAssemblySetup` · `MSTestSettings` |
| 8 | `TestReport/` *(بينعمل وقت التشغيل)* | `ReportManager` |

### متتبّع المشاكل الخمسة (سلايد 61)

| المشكلة | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| ❶ Hardcoded Data | ❌ | ❌ | ❌ | ✅ | ✅✅ | ✅ | ✅ | ✅ |
| ❷ Duplicated Locators | ❌ | ❌ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| ❸ Rigid Fixed Wait | ❌ | ❌ | ❌ | ❌ | ❌ | ✅ | ✅ | ✅ |
| ❹ No Shared Browser | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ✅ | ✅ |
| ❺ No Reporting | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ | ✅ |
| ⚠️ متصفح بيضل مفتوح عند الفشل | ❌ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |

---

## ▶️ التشغيل (مرة وحدة قبل الحصة)
0. **شغّل EduShop:** الـ Backend + PostgreSQL + Angular (`ng serve` على البورت 4200). تأكد إنك بتقدر تسجّل دخول يدوي بـ `customer@test.com`.
1. افتح `SeleniumReview.sln` بـ **Visual Studio 2022**.
2. **Build → Build Solution** ← Visual Studio بينزّل الباكجات لحاله (بدّه إنترنت أول مرة).
3. **Test → Test Explorer** ← رح تشوف 8 مشاريع. شغّل أي مرحلة لحالها (كليك يمين على المشروع ← Run).

> ✅ ما في ولا مسار `C:\Users\...` لازم تعدّله: مسار الإكسل والتقرير بينحسبوا تلقائيًا من فولدر المشروع (بالأصلي كانوا مكتوبين يدوي).
> ✅ ما في داعي لباكج `Selenium.WebDriver.ChromeDriver`: الـ **Selenium Manager** (موجود بـ Selenium 4.6+) بينزّل الدرايفر المناسب لنسخة كروم عندك.
> 💡 بدك التيستات تشتغل بدون ما تفتح نافذة؟ بـ `Helpers/ManageDriver.cs` شيل الـ `//` عن سطر `--headless=new`.

---

## 👩‍🏫 طريقة الشرح المقترحة (تقريبًا 90 دقيقة)

لكل مرحلة نفس الإيقاع:
1. **ذكّرهم بالمشكلة** (من قسم "اللي لسا موجود" بالمرحلة اللي قبل).
2. **افتح `WhatChanged.diff`** بالمرحلة الجديدة ← بيورجيك بالضبط شو انضاف (أخضر) وشو انشال (أحمر). Visual Studio بيعرضه ملوّن.
3. **افتح التيست** وخليهم يقرأوه بصوت عالي. كل ما صار التيست أوضح، الطلاب بيحسّوا بالفرق لحالهم.
4. **شغّل** وورجيهم النتيجة.
5. **اسأل** من قسم 🎤 بالـ `README.md` تبع المرحلة.

| الوقت | المرحلة | النقطة اللي لازم تثبت |
|---|---|---|
| 10 د | 1 | خطوات Selenium الثمانية + اكتشاف المشاكل |
| 10 د | 2 | Single Responsibility + `[TestCleanup]` |
| 15 د | 3 | **POM**: غيّر Locator واحد وشوف كم ملف تأثر |
| 5 د | 4 | One Source of Truth |
| 15 د | 5 | **DDT** — ضيف صف بالإكسل بدون ما تلمس الكود |
| 15 د | 6 | **FluentWait** بدل `Thread.Sleep` + قارن الوقت |
| 10 د | 7 | Assembly vs Class vs Test level |
| 10 د | 8 | افتح التقرير + خلي تيست يفشل وشوف الصورة |

---

## 📂 الهيكلة النهائية (المرحلة 8): نفس هيكلة EduShopTest
```
Phase8_Reporting/
├── Data/
│   ├── GlobalConstants.cs        ← URLs + Credentials + Paths
│   └── TestUser.cs               ← موديل بيانات صف الإكسل
├── Helpers/
│   ├── ManageDriver.cs           ← فتح/تسكير المتصفح
│   ├── CommonMethods.cs          ← Navigate, Wait, ClearSession, Highlight, Excel, Screenshot
│   └── ReportManager.cs          ← تقرير HTML
├── POM/
│   ├── LoginPage.cs              ← Locators + Actions لصفحة /login
│   └── NavbarPage.cs             ← الـ Navbar (اسم اليوزر بعد الدخول)
├── AssistantMethods/
│   └── Login_AssistantMethods.cs ← FillLoginForm + ReadLoginDataFromExcel
├── TestMethods/
│   ├── TestAssemblySetup.cs      ← بداية ونهاية الـ Run
│   └── Login_TestMethods.cs      ← TC1 + DDT (TC2..TC4)
├── TestData/EduShopTestData.xlsx ← شيت Login (جديد) + شيت Register (الأصلي)
└── TestReport/index.html         ← بينعمل بعد التشغيل
```
بعد المرحلة 8، الطلاب بيقدروا يفتحوا مشروع EduShopTest الأصلي ويفهموا كل ملف فيه: نفس الطريقة، بس مطبّقة على Register و Home و Cart كمان.

**قاعدة الطبقات:** `TestMethods → AssistantMethods → POM → Selenium`. ما في طبقة بتتخطّى طبقة.

---

## 📝 ملاحظات للمدرّس
- **Bytescout بيعدّ من 0** (`Cell(0,0)` = A1). السلايد 77 بيكتب الأعمدة من 1، بس الكود الحقيقي بمشروع EduShopTest بيستعمل 0، وهون كمان 0. نبّه الطلاب لهالنقطة.
- **Bytescout.Spreadsheet بيشتغل على Windows بس**، وهاد مش مشكلة مع Visual Studio.
- **تقرير ExtentReports 4** بيطلع باسم `index.html` جوّا الفولدر `TestReport`، مش باسم `EduShopTestReport.html` المكتوب بالـ GlobalConstants الأصلي.
- **3 أشياء بمشروع EduShopTest الأصلي بتستاهل تنحكى:**
  1. `MSTestSettings.cs` فيه `Parallelize(MethodLevel)` مع متصفح static مشترك، فالتيستات ممكن تتصادم بنفس النافذة. هون استعملنا `DoNotParallelize` (المرحلة 7).
  2. تيست الـ Register DDT بيلفّ على الصفوف 3 لـ 5، بس الإكسل فيه صف بيانات واحد (صف 1)، فالصفوف اللي بيقراها فاضية.
  3. ما في تنضيف للجلسة بين التيستات مع إنه المتصفح مشترك. هون أضفنا `ClearSession()` (المرحلة 7).
