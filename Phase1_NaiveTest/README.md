# المرحلة 1 — أول تيست (The Naive Test)

> 📍 تقابل في السلايدات: **Part 1 — Writing Your First Test** (سلايد 59–61)
> ⚠️ قبل ما تشغّل: لازم EduShop يكون شغّال (Angular على `localhost:4200` + الـ Backend + الداتابيس)

## الفكرة بجملة
نكتب تيست Login على EduShop **شغّال 100%** بأبسط طريقة ممكنة: كل شي داخل ميثود واحدة. بعدين نطلّع منه المشاكل.

## الملفات
| الملف | شو فيه |
|---|---|
| `LoginTests.cs` | تيستين: `TestValidLoginAsCustomer_TC1` (دخول صحيح كـ customer) و `TestInvalidLogin_UnregisteredEmail_TC2` (إيميل مش مسجّل) |

## خطوات أي تيست Selenium (سلايد 24–25) — موجودة كلها هون
1. Create WebDriver ← `new ChromeDriver()`
2. Navigate ← `GoToUrl("http://localhost:4200/login")`
3. Locate element ← `FindElement(By.XPath("//input[@type='email']"))`
4. Perform action ← `SendKeys` / `Click`
5. Expected output ← `"http://localhost:4200/"`
6. Run
7. Compare ← `Assert.AreEqual(...)`
8. Close ← `driver.Quit()`

## 💡 ليش XPath؟
فورم الـ Login بـ Angular **ما فيه `id`** للحقول، فبنستعمل XPath بالـ attribute `type` (سلايد 51):
`//input[@type='email']` · `//input[@type='password']` · `//button[@type='submit']`
ورسالة الخطأ الحمرا هي Bootstrap `alert-danger` ← CSS Selector: `.alert-danger`

## المشاكل اللي لازم الطلاب يكتشفوها 🔎
ابحث بالكود عن كلمة `PROBLEM`:

| # | المشكلة | وين بتبيّن | بتنحل بـ |
|---|---|---|---|
| 1 | **Hardcoded Data**: الرابط والإيميل والباسورد مكتوبين جوّا التيست | `"customer@test.com"`, `"http://localhost:4200/login"` | المرحلة 4 + 5 |
| 2 | **Duplicated Locators**: `//input[@type='email']` منسوخ بكل تيست | TC1 و TC2 | المرحلة 3 |
| 3 | **Rigid Fixed Wait**: `Thread.Sleep(2000)` | بعد الـ Click | المرحلة 6 |
| 4 | **No Shared Browser**: كل تيست بيفتح كروم خاص فيه | `new ChromeDriver()` مرتين | المرحلة 7 |
| 5 | **No Reporting**: لو فشل التيست، بيطلع بس سطر Error واحد | — | المرحلة 8 |
| ⚠️ | **مشكلة مخفية:** لو الـ Assert فشل، `driver.Quit()` ما بيتنفّذ والمتصفح بيضل مفتوح | آخر سطرين | المرحلة 2 |

## 🎤 اسأل الطلاب
- قارن TC1 و TC2 سطر بسطر: كم سطر **متطابق**؟ (تقريبًا كلهم!)
- لو مطوّر الـ Angular غيّر `type="email"` لـ `type="text"`، كم مكان لازم نعدّل؟ ولو عندنا 17 تيست مثل مشروع EduShopTest؟
- خلي الـ Assert يفشل عمدًا (غيّر الرابط المتوقع) وشغّل: شو صار بالمتصفح؟ ليش؟

## ⏭️ الخطوة الجاية
نبلّش نرتّب: كل ملف إله **مسؤولية وحدة** ← المرحلة 2.
