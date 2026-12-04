# المرحلة 5 — Data-Driven Testing (DDT)

> 📍 تقابل في السلايدات: **Part 5 — Data-Driven Testing** (سلايد 74–78)

## المشكلة اللي بنحلها
مشروع EduShopTest الأصلي فيه TC2 و TC3 و TC4 لصفحة الدخول: **3 ميثودات 90% منها نفس الكود**، والفرق بس بالإيميل والباسورد. وكل حالة جديدة بدها ميثود جديدة.

## الفكرة بجملة
**Same Code. Different Data.** ميثود وحدة بتلفّ على صفوف ملف Excel، وكل صف = سيناريو.

## شو تغيّر عن المرحلة 4
| الملف | الحالة | ليش |
|---|---|---|
| `TestData/` | 📁 فولدر جديد | مكان ملفات البيانات (مش كود) |
| `TestData/EduShopTestData.xlsx` | 🆕 جديد | شيت `Login` جديد (+ شيت `Register` الأصلي زي ما هو) |
| `Data/TestUser.cs` | 🆕 جديد | Object بيحمل بيانات الصف (بدل strings منفصلين) |
| `Data/GlobalConstants.cs` | ✏️ معدّل | ضفنا مسار ملف الإكسل · شلنا `unregisteredEmail` لأنه صار بالإكسل |
| `AssistantMethods/Login_AssistantMethods.cs` | ✏️ معدّل | `FillLoginForm(TestUser)` + `ReadLoginDataFromExcel(row)` |
| `TestMethods/Login_TestMethods.cs` | ✏️ معدّل | TC2 صار `TestInvalidLogin_DDT` |
| `.csproj` | ✏️ معدّل | ضفنا باكج `Bytescout.Spreadsheet` |

## ملف الإكسل (شيت Login)
| | A: TestCase | B: Email | C: Password | D: ExpectError |
|---|---|---|---|---|
| **صف 0** | *Headers* | | | |
| **صف 1** | TC2 | notregistered@example.com | SomePass123! | Yes |
| **صف 2** | TC3 | customer@test.com | WrongPassword99! | Yes |
| **صف 3** | TC4 | *(فاضي)* | SomePassword123! | No |

> **ليش TC4 = `No`؟** لما الإيميل فاضي، المتصفح نفسه بيمنع الإرسال (HTML validation)، فالطلب ما بيوصل للسيرفر وما بتطلع الرسالة الحمرا. بس بنتأكد إنه اليوزر ضل على `/login`. نفس فحص TC4 بالمشروع الأصلي.

> ⚠️ **Bytescout بيعدّ من 0**: الصف 0 هو العناوين، والعمود 0 هو أول عمود (A).
> اللوب بيوقف لحاله عند أول صف عمود الـ TestCase فيه فاضي ← **ضيف صف = تيست جديد ببلاش**.

## ليش Object مش strings؟ (سلايد 76)
```csharp
// ❌ أي واحد الإيميل وأي واحد الباسورد؟ الكومبايلر ما رح ينبّهك لو بدّلتهم
FillLoginForm("Customer123!", "customer@test.com");

// ✅ كل حقل اسمه واضح
FillLoginForm(new TestUser { email = "customer@test.com", password = "Customer123!" });
```

## ليش ما في `throw` جوّا اللوب؟ (سلايد 78)
لو TC2 فشل، ما بدنا يوقف TC3 و TC4. بنجمع الأخطاء بـ `failures` وبالآخر:
```csharp
Assert.AreEqual(0, failures.Count, string.Join(Environment.NewLine, failures));
```
← التيست بيفشل **مرة وحدة** وبيعرض كل الصفوف اللي فشلت مع بعض.

## 🎤 تمرين حي
1. افتح الإكسل وضيف صف: `TC5 | admin@test.com | WrongAdmin1! | Yes` ← شغّل بدون ما تلمس الكود.
2. غيّر صف TC3 وحط الباسورد الصح `Customer123!` ← شوف رسالة الفشل: بتحكيلك **أي صف** فشل وليش.

## ❌ اللي لسا موجود
`Thread.Sleep` · كود فتح الإكسل مكتوب جوّا `Login_AssistantMethods` (والـ Register بده نفسه ← رح ننسخه) · متصفح لكل تيست · ما في تقرير

## ⏭️ الخطوة الجاية
نطلّع الكود المشترك لـ Helpers ونودّع `Thread.Sleep` ← **Helpers & DRY** (المرحلة 6).
