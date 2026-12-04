# المرحلة 4 — الثوابت (Constants)

> 📍 تقابل في السلايدات: **Part 4 — Constants** (سلايد 70–73)

## المشكلة اللي بنحلها
**Magic Strings:** `"http://localhost:4200/login"` و `"customer@test.com"` مكتوبين بأكتر من مكان. غلطة إملائية بنسخة وحدة = تيست بيفشل وما بتعرف ليش.

## الفكرة بجملة
**One Source of Truth:** أي قيمة بتنستعمل بأكتر من مكان، بتنحط بـ `GlobalConstants`. بتعرّفها مرة، بتغيّرها مرة.

## شو تغيّر عن المرحلة 3
| الملف | الحالة | ليش |
|---|---|---|
| `Data/` | 📁 فولدر جديد | أول مرة بنحتاجه: مكان الثوابت والموديلات |
| `Data/GlobalConstants.cs` | 🆕 جديد | URLs + Credentials + Invalid Test Data |
| `TestMethods/Login_TestMethods.cs` | ✏️ معدّل | ولا string مكتوب جوّا التيست |

## محتوى GlobalConstants (3 أقسام)
```csharp
// ── URLs ──
baseUrl, loginLink, homePageUrl
// ── Seeded Credentials (DataSeeder) ──
customerEmail, customerPassword
// ── Invalid Test Data ──
unregisteredEmail, anyPassword
```
> نفس الأسماء الموجودة بـ `GlobalConstants.cs` بمشروع EduShopTest الأصلي.

## قبل / بعد
```csharp
// ❌ قبل
CommonMethods.NavigateToURL("http://localhost:4200/login");
Login_AssistantMethods.FillLoginForm("customer@test.com", "Customer123!");

// ✅ بعد
CommonMethods.NavigateToURL(GlobalConstants.loginLink);
Login_AssistantMethods.FillLoginForm(GlobalConstants.customerEmail, GlobalConstants.customerPassword);
```

## 💡 فايدة إضافية
لو كتبت `GlobalConstants.loginLnk` (غلط إملائي) ← **الكومبايلر بيطلّع Error فورًا**.
لو كتبت `"http://localhost:4200/lgoin"` (غلط إملائي) ← ما حدا بيلاحظ لحتى يفشل التيست.

## 🎤 اسأل الطلاب
- لو بدنا نشغّل التيستات على بورت تاني (مثلًا `4300`)، كم مكان لازم نغيّر؟ (**ملف واحد**: GlobalConstants)
- هل في أي قيمة لسا مكتوبة "يدوي" بالتيست؟

## ❌ اللي لسا موجود
كل سيناريو خطأ (إيميل مش مسجّل، باسورد غلط، إيميل فاضي...) بدّه **ميثود منسوخة** خاصة فيه · `Thread.Sleep` · متصفح لكل تيست · ما في تقرير

## ⏭️ الخطوة الجاية
ميثود وحدة بتشتغل على كل السيناريوهات من Excel ← **Data-Driven Testing** (المرحلة 5).
