# المرحلة 3 — Page Object Model (POM)

> 📍 تقابل في السلايدات: **Part 3 — Page Object Model** (سلايد 66–69)

## المشكلة اللي بنحلها
**Duplicated Locators:** `//input[@type='email']` مكتوب بكل تيست. لو تغيّر الـ HTML تبع Angular، لازم نلفّ على كل التيستات.

## الفكرة بجملة
كل صفحة إلها **كلاس**. الـ Locators بتتعرّف فيه **مرة وحدة** وبتكون `private`، والتيست بيستعمل ميثودات بأسماء واضحة مثل `EnterEmail`.

## شو تغيّر عن المرحلة 2
| الملف | الحالة | ليش |
|---|---|---|
| `POM/` | 📁 فولدر جديد | أول مرة بنحتاجه |
| `AssistantMethods/` | 📁 فولدر جديد | أول مرة بنحتاجه |
| `POM/LoginPage.cs` | 🆕 جديد | 4 locators + 4 ميثودات لصفحة `/login` |
| `POM/NavbarPage.cs` | 🆕 جديد | الـ dropdown تبع اسم اليوزر، **بيبيّن بس بعد تسجيل الدخول** |
| `AssistantMethods/Login_AssistantMethods.cs` | 🆕 جديد | `FillLoginForm` = إيميل + باسورد + كبسة بسطر واحد |
| `TestMethods/Login_TestMethods.cs` | ✏️ معدّل | ما عاد فيه ولا `By.` |

> نفس أسماء الكلاسات والميثودات الموجودة بمشروع EduShopTest الأصلي (`EnterEmail`, `ClickSubmitButton`, `GetErrorMessage`...).

## الطبقات (Data flows downward)
```
TestMethods  →  AssistantMethods  →  POM  →  Selenium
   (Assert)       (FillLoginForm)     (Locators)
```

## قبل / بعد
```csharp
// ❌ قبل: التيست بيعرف الـ HTML
ManageDriver.driver.FindElement(By.XPath("//input[@type='email']")).SendKeys("customer@test.com");
ManageDriver.driver.FindElement(By.XPath("//input[@type='password']")).SendKeys("Customer123!");
ManageDriver.driver.FindElement(By.XPath("//button[@type='submit']")).Click();

// ✅ بعد: التيست بيحكي شو بدنا، مش كيف
Login_AssistantMethods.FillLoginForm("customer@test.com", "Customer123!");
```

## 💡 Locators صفحة الدخول
| العنصر | Locator | ليش هيك؟ |
|---|---|---|
| Email | `//input[@type='email']` | فورم Angular ما فيه `id` ← XPath بالـ attribute (سلايد 51) |
| Password | `//input[@type='password']` | نفس الشي |
| Sign In | `//button[@type='submit']` | زر الإرسال الوحيد بالفورم |
| رسالة الخطأ | `.alert-danger` | Bootstrap class ← CSS Selector أقصر |
| Navbar user | `.dropdown-toggle` | بيبيّن **بس** لما اليوزر يكون مسجّل دخول |

تأكد من الـ uniqueness بـ DevTools: `Ctrl+F` ← لازم تطلع **1 of 1** (سلايد 32).

## 🎤 تمرين حي (5 دقايق)
1. افتح `LoginPage.cs` وغيّر `//input[@type='email']` لـ `//input[@type='mail']` وشغّل ← **التيستين فشلوا**.
2. رجّعها ← **التيستين نجحوا**.
3. السؤال: كم ملف عدّلنا؟ **واحد بس**. بالمرحلة 1 كان لازم نعدّل كل تيست لحاله.

## ❌ اللي لسا موجود
الإيميل والرابط لسا مكتوبين جوّا التيست · `Thread.Sleep` · متصفح لكل تيست · ما في تقرير

## ⏭️ الخطوة الجاية
نجمع كل القيم الثابتة بمكان واحد ← **Constants** (المرحلة 4).
