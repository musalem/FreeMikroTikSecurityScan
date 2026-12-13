<div align="center">

<img src="FreeMikroTikSecurityScan/Resources/mslogo.png" alt="MusaleM" width="110" />

# FreeMikroTikSecurityScan

**A read-only defensive audit tool for MikroTik RouterOS devices.**
**أداة فحص أمني دفاعية «للقراءة فقط» لأجهزة MikroTik RouterOS.**

![Platform](https://img.shields.io/badge/platform-Windows-0078D6?logo=windows&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.8-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-7-239120?logo=csharp&logoColor=white)
![Mode](https://img.shields.io/badge/mode-read--only-2EA44F)
![License](https://img.shields.io/badge/license-source--available-orange)

**[🇬🇧 English](#english)** &nbsp;·&nbsp; **[🇪🇬 العربية](#arabic)**

</div>

---

<a id="english"></a>

<div align="center">

## 🇬🇧 English

Checks a router against the *MikroTrick* vulnerability and common signs of compromise — without changing a single setting.

[Features](#-features) · [Getting started](#-getting-started) · [License](#-license)

</div>

> [!IMPORTANT]
> **Authorized use only.** Run this tool exclusively against devices you own or have explicit written permission to assess.

## ✨ Features

| # | Check | RouterOS command (read-only) |
|:-:|---|---|
| 1 | RouterOS version compared against known patched builds | `/system/resource/print` |
| 2 | Suspicious user accounts (e.g. `ops`, or names starting with `-`) | `/user/print` |
| 3 | SSH service exposure (disabled / unrestricted / address-restricted) | `/ip/service/print` |
| 4 | Indicators of compromise in logs (patterns + known malicious IPs) | `/log/print` |
| 5 | Unexpected scheduler tasks and stored scripts | `/system/scheduler/print`, `/system/script/print` |

- 🔒 **Strictly read-only** — only `print` commands are ever sent.
- 🔐 **Real TLS support** for API-SSL (port `8729`).
- 🎨 **Colour-coded report** (info / success / warning / danger) with one-click export to `.txt`.
- 🌐 **Arabic RTL interface**, responsive during scans (background execution).
- 🔑 **No credential storage** — the password lives in memory for the current session only.

## 🧭 How it works

```mermaid
flowchart LR
    A[Connect<br/>API 8728 / API-SSL 8729] --> B[Login]
    B --> C[Version]
    C --> D[Users]
    D --> E[SSH exposure]
    E --> F[Log IoCs]
    F --> G[Scheduler & scripts]
    G --> H[Colour-coded report<br/>+ .txt export]
```

## 🚀 Getting started

### Requirements

- Windows 7 or later with **.NET Framework 4.8**
- Visual Studio 2017 or newer (to build from source)
- The RouterOS **API** (or **API-SSL**) service enabled on the target router

### Build

```text
1. Extract the project to a short, English-only path (e.g. C:\Dev\MikroTikScanner)
2. Open FreeMikroTikSecurityScan.sln
3. Build → Rebuild Solution   (expect "0 Errors")
```

Or from a Developer Command Prompt:

```bat
msbuild FreeMikroTikSecurityScan.sln /p:Configuration=Release
```

The executable is produced in `FreeMikroTikSecurityScan\bin\Release\`.

### Usage

1. Enter the router IP, username and password.
2. Tick **API-SSL** only if that service is enabled on the router (port `8729`); otherwise port `8728` is used.
3. *(Optional)* Click **Test connection** to verify login without scanning.
4. Click **Start full scan**, then **Save report** to export the results.

> [!TIP]
> Use an account with read-only permissions, and disable the API service again after scanning if you don't need it permanently.

## ⚙️ Configuration

Detection data lives at the top of `Main.cs` and should be reviewed regularly:

| Field | Purpose |
|---|---|
| `safeVersions` | RouterOS builds known to include the fix |
| `iocPatterns` | Log patterns that indicate exploitation |
| `knownBadIps` | Publicly reported attacker addresses (guidance only) |

## 🗂️ Project structure

```text
FreeMikroTikSecurityScan.sln
LICENSE
README.md
FreeMikroTikSecurityScan/
├─ Program.cs                 Application entry point
├─ Main.cs                    UI logic and scan steps
├─ Main.Designer.cs           UI layout
├─ Main.resx                  Form resources
├─ MikroTikApiClient.cs       RouterOS API protocol client (TCP / TLS)
├─ ScanMessage.cs             Message model and severity levels
├─ App.config
├─ mss.ico
├─ Properties/                AssemblyInfo, manifest, resources, settings
└─ Resources/                 Branding images
```

## 🛡️ Security notes

- Credentials are used only for the live session and are never saved or transmitted anywhere else.
- With API-SSL enabled, the router certificate is accepted automatically (self-signed certificates are the norm on MikroTik). This provides **encryption, not router identity verification** — use it on trusted networks.
- Findings are indicators, not proof. Always verify manually and consult the official MikroTik advisories.

## ⚠️ Known limitations

- **RouterOS older than 6.43:** the legacy challenge–response login is best-effort; modern versions are unaffected.
- **Log analysis** uses simple pattern matching and may produce false positives or miss new techniques — keep `iocPatterns` and `knownBadIps` up to date.

## 🤝 Contributing

Bug reports and suggestions are welcome through the issue tracker. By submitting a contribution you agree to the contribution terms in the [LICENSE](LICENSE).

## 📄 License

This project is **source-available**, not open source. You may read, build and run it for personal, educational and internal use, but redistribution, resale and commercial use require written permission. Branding assets (logos and icons) are not licensed for reuse.

See [LICENSE](LICENSE) for the full terms. For commercial licensing, contact the author.

## 👤 Author

**Mustafa Shaheen** — MusaleM for Software™

[![Email](https://img.shields.io/badge/email-m.shaheenx%40gmail.com-D14836?logo=gmail&logoColor=white)](mailto:m.shaheenx@gmail.com)
[![WhatsApp](https://img.shields.io/badge/WhatsApp-%2B20%20122%20308%204810-25D366?logo=whatsapp&logoColor=white)](https://wa.me/201223084810)
[![Website](https://img.shields.io/badge/website-musalem.github.io%2Fstore-0A66C2)](https://musalem.github.io/store)

<div align="center">

© 2026 MusaleM for Software. All rights reserved.

</div>

---

<a id="arabic"></a>

<div align="center">

## 🇪🇬 العربية

تفحص الراوتر ضد ثغرة *MikroTrick* ومؤشرات الاختراق الشائعة — دون تعديل أي إعداد.

</div>

<div dir="rtl">

> **⚠️ مهم — للاستخدام المصرّح به فقط.** استخدم الأداة حصريًا على أجهزة تملكها أو لديك إذن كتابي صريح بفحصها.

## ✨ المزايا

| # | الفحص | الأمر المستخدم (قراءة فقط) |
|:-:|---|---|
| 1 | مقارنة نسخة RouterOS بالإصدارات المصحّحة المعروفة | `/system/resource/print` |
| 2 | حسابات مستخدمين مشبوهة (مثل `ops` أو أسماء تبدأ بـ `-`) | `/user/print` |
| 3 | تعرّض خدمة SSH (معطّلة / مفتوحة / مقيّدة بعناوين) | `/ip/service/print` |
| 4 | مؤشرات اختراق في السجلات (أنماط + عناوين IP معروفة) | `/log/print` |
| 5 | مهام مجدولة وسكربتات غير متوقعة | `/system/scheduler/print` ، `/system/script/print` |

- 🔒 **قراءة فقط بالكامل** — لا تُرسل سوى أوامر `print`.
- 🔐 **دعم TLS فعلي** لـ API-SSL (المنفذ `8729`).
- 🎨 **تقرير ملوّن** حسب الخطورة مع حفظه كملف `.txt`.
- 🌐 **واجهة عربية RTL** تبقى مستجيبة أثناء الفحص.
- 🔑 **لا تخزين لكلمة المرور** — تبقى في الذاكرة طوال الجلسة فقط.

## 🧭 آلية العمل

```mermaid
flowchart LR
    A[اتصال<br/>8728 / 8729] --> B[تسجيل الدخول]
    B --> C[النسخة]
    C --> D[المستخدمون]
    D --> E[SSH]
    E --> F[السجلات]
    F --> G[المهام والسكربتات]
    G --> H[تقرير ملوّن<br/>+ تصدير txt]
```

## 🚀 البدء السريع

### المتطلبات

- Windows 7 أو أحدث مع **.NET Framework 4.8**
- Visual Studio 2017 أو أحدث (للبناء من المصدر)
- تفعيل خدمة **API** (أو **API-SSL**) على الراوتر

### البناء

1. فُك ضغط المشروع في مسار قصير بالإنجليزية (مثل `C:\Dev\MikroTikScanner`).
2. افتح `FreeMikroTikSecurityScan.sln`.
3. **Build → Rebuild Solution** وتأكد من «0 Errors».

أو من موجّه أوامر المطوّر:

```bat
msbuild FreeMikroTikSecurityScan.sln /p:Configuration=Release
```

يظهر الملف التنفيذي في `FreeMikroTikSecurityScan\bin\Release\`.

### الاستخدام

1. أدخل عنوان IP للراوتر واسم المستخدم وكلمة المرور.
2. فعّل **API-SSL** فقط إن كانت الخدمة مفعّلة على الراوتر (المنفذ `8729`)، وإلا يُستخدم المنفذ `8728`.
3. *(اختياري)* اضغط **اختبار الاتصال** للتأكد من الدخول دون فحص.
4. اضغط **بدء الفحص الشامل**، ثم **حفظ التقرير** لتصدير النتائج.

> **💡 نصيحة:** استخدم حسابًا بصلاحيات قراءة فقط، وعطّل خدمة API بعد الفحص إن لم تكن بحاجة لها دائمًا.

## ⚙️ الإعدادات

بيانات الكشف في أعلى الملف `Main.cs` وتستحق المراجعة الدورية:

| الحقل | الغرض |
|---|---|
| `safeVersions` | إصدارات RouterOS المعروفة باحتوائها على الإصلاح |
| `iocPatterns` | أنماط في السجلات تدل على الاستغلال |
| `knownBadIps` | عناوين مهاجمين وردت في تقارير عامة (للاسترشاد فقط) |

## 🗂️ هيكل المشروع

```text
FreeMikroTikSecurityScan.sln
LICENSE
README.md
FreeMikroTikSecurityScan/
├─ Program.cs                 نقطة دخول التطبيق
├─ Main.cs                    منطق الواجهة وخطوات الفحص
├─ Main.Designer.cs           تصميم الواجهة
├─ Main.resx                  موارد النموذج
├─ MikroTikApiClient.cs       عميل بروتوكول RouterOS API (TCP / TLS)
├─ ScanMessage.cs             نموذج الرسائل ومستويات الخطورة
├─ App.config
├─ mss.ico
├─ Properties/                AssemblyInfo والمانيفست والموارد والإعدادات
└─ Resources/                 صور الهوية
```

## 🛡️ ملاحظات أمنية

- تُستخدم بيانات الدخول للجلسة الحالية فقط ولا تُحفظ ولا تُرسل لأي جهة.
- عند تفعيل API-SSL تُقبل شهادة الراوتر تلقائيًا (الشائع أنها ذاتية التوقيع): هذا **تشفير وليس تحققًا من هوية الراوتر**، فاستخدمه على شبكات موثوقة.
- النتائج مؤشرات وليست إثباتًا؛ راجعها يدويًا وارجع لنشرات MikroTik الرسمية.

## ⚠️ قيود معروفة

- **RouterOS الأقدم من 6.43:** تسجيل الدخول بطريقة التحدي/الاستجابة القديمة يعمل بأفضل جهد؛ الإصدارات الحديثة غير متأثرة.
- **تحليل السجلات** يعتمد على مطابقة نصية بسيطة وقد يعطي إنذارات كاذبة أو يفوّت أساليب جديدة — حدّث `iocPatterns` و`knownBadIps` دوريًا.

## 🤝 المساهمة

بلاغات الأخطاء والاقتراحات مرحّب بها عبر قسم Issues. بتقديم أي مساهمة فأنت توافق على شروط المساهمات الواردة في ملف [LICENSE](LICENSE).

## 📄 الترخيص

المشروع **مفتوح المصدر للاطلاع (Source-Available)** وليس مفتوح المصدر بالمعنى الكامل. يمكنك قراءته وبناؤه وتشغيله للاستخدام الشخصي والتعليمي والداخلي، أما إعادة التوزيع والبيع والاستخدام التجاري فتتطلب إذنًا كتابيًا. شعارات وأيقونات المشروع غير مرخّصة لإعادة الاستخدام.

الشروط الكاملة في ملف [LICENSE](LICENSE) (النص الإنجليزي هو المرجع). للترخيص التجاري تواصل مع المطوّر.

## 👤 المطوّر

**مصطفى شاهين (Mustafa Shaheen)** — مُسالم للبرمجيات™ (MusaleM for Software)

[![Email](https://img.shields.io/badge/email-m.shaheenx%40gmail.com-D14836?logo=gmail&logoColor=white)](mailto:m.shaheenx@gmail.com)
[![WhatsApp](https://img.shields.io/badge/WhatsApp-%2B20%20122%20308%204810-25D366?logo=whatsapp&logoColor=white)](https://wa.me/201223084810)
[![Website](https://img.shields.io/badge/website-musalem.github.io%2Fstore-0A66C2)](https://musalem.github.io/store)

<div align="center">

© 2026 مُسالم للبرمجيات. جميع الحقوق محفوظة.

</div>

</div>

<div align="center">

[⬆ Back to top / العودة للأعلى](#freemikrotiksecurityscan)

</div>
