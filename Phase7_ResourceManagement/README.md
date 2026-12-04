# المرحلة 7 — إدارة الموارد (Resource Management)

> 📍 تقابل في السلايدات: **Part 7 — Resource Management** (سلايد 83–86)

## المشكلة اللي بنحلها
**No Shared Browser:** `[TestInitialize]` بيفتح كروم **قبل كل تيست**، و `[TestCleanup]` بيسكّره بعده. فتح كروم عملية تقيلة وبطيئة. مشروع EduShopTest فيه 17 تيست، يعني 17 مرة فتح وتسكير.

## الفكرة بجملة
**Open once. Close once.** نفتح المتصفح مرة وحدة قبل أول تيست بالمشروع كله، ونسكّره مرة وحدة بعد آخر تيست.

## شو تغيّر عن المرحلة 6
| الملف | الحالة | ليش |
|---|---|---|
| `TestMethods/TestAssemblySetup.cs` | 🆕 جديد | `[AssemblyInitialize]` + `[AssemblyCleanup]` (نفس ملف المشروع الأصلي) |
| `MSTestSettings.cs` | 🆕 جديد | `[assembly: DoNotParallelize]`: التيستات بتشارك نفس المتصفح فلازم تمشي ورا بعض |
| `Helpers/CommonMethods.cs` | ✏️ معدّل | + `ClearSession()` |
| `TestMethods/Login_TestMethods.cs` | ✏️ معدّل | `[TestInitialize]` ما عاد يفتح متصفح، صار بس ينضّف الجلسة · **انشال** `[TestCleanup]` |

## الفرق بين المستويات الثلاثة
| Attribute | بيشتغل... | كم مرة بالـ Run؟ |
|---|---|---|
| `[TestInitialize]` / `[TestCleanup]` | قبل/بعد **كل تيست** | عدد التيستات |
| `[ClassInitialize]` / `[ClassCleanup]` | قبل/بعد **كل كلاس** | عدد الكلاسات |
| `[AssemblyInitialize]` / `[AssemblyCleanup]` | قبل/بعد **المشروع كله** | **مرة وحدة** ✅ |

## قبل / بعد
```csharp
// ❌ قبل: بكل كلاس تيست
[TestInitialize] public void Setup()   => ManageDriver.MaximizeDriver();   // متصفح جديد 🐢
[TestCleanup]    public void Cleanup() => ManageDriver.CloseDriver();

// ✅ بعد: بملف واحد للمشروع كله (TestAssemblySetup.cs)
[AssemblyInitialize] public static void AssemblyInit(TestContext context) => ManageDriver.MaximizeDriver();
[AssemblyCleanup]    public static void AssemblyCleanup()                  => ManageDriver.CloseDriver();

// وبكلاس التيست بيضل بس تنضيف سريع
[TestInitialize] public void StartClean() => CommonMethods.ClearSession();   // ⚡
```

## ⚠️ 3 نقاط مهمة لازم تنحكى
1. **المتصفح المشترك = حالة مشتركة:** TC1 بيسجّل دخول كـ customer. لو التيست اللي بعده فتح `/login`، رح يلاقي اليوزر **لسا مسجّل دخول**! عشان هيك `ClearSession()` بتمسح الـ cookies والـ localStorage (وين Angular بيحفظ التوكن) قبل كل تيست، **بدون** ما تفتح متصفح جديد.
2. **ممنوع Parallel مع متصفح مشترك:** لو تيستين اشتغلوا بنفس اللحظة على نفس النافذة، رح يكتبوا فوق بعض. عشان هيك `DoNotParallelize`.
   ⚠️ مشروع EduShopTest الأصلي فيه `[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]` مع متصفح static مشترك، وهاد بالضبط الوضع اللي لازم نتجنّبه.
3. كل تيست بيبلّش بـ `NavigateToURL(loginLink)`، فما بيفرق وين خلّص التيست اللي قبله.

## 🎤 اسأل الطلاب
- شغّل المرحلة 6 وعدّ كم مرة فتح كروم. شغّل المرحلة 7 وعدّ. (2 ← 1، ومع كل كلاس جديد الفرق بيكبر)
- شيل سطر `ClearSession()` وشغّل: شو بيصير بالـ DDT بعد ما TC1 يسجّل دخول؟
- لو ضفنا `Register_TestMethods`، هل بدّه يفتح متصفح؟ (لا، المتصفح مفتوح أصلًا)

## ❌ اللي لسا موجود
لما يفشل تيست، الصورة بتنحفظ بس ما في **تقرير** بيجمع النتائج والخطوات والصور بمكان واحد.

## ⏭️ الخطوة الجاية
تقرير HTML كامل ← **Reporting** (المرحلة 8).
