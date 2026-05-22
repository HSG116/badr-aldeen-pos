# محمصة بدر الدين — نظام إدارة المبيعات والمخزون

<p align="center">
  <strong>Badr Al-Deen POS & Inventory Management System</strong><br/>
  نظام احترافي لإدارة المبيعات والمخزون لمحمصة مكسرات وقهوة فاخرة
</p>

---

## المعمارية (Architecture)

```
BadrAlDeen.sln
├── src/
│   ├── BadrAlDeen.Domain/          # Entities, Interfaces (Core)
│   ├── BadrAlDeen.Application/     # Services, DTOs, Business Logic
│   ├── BadrAlDeen.Infrastructure/  # EF Core, Repositories, Data Access
│   └── BadrAlDeen.WPF/            # WPF Presentation Layer
│       ├── Views/                  # XAML Views (Auth, Dashboard, POS, etc.)
│       ├── ViewModels/             # MVVM ViewModels (CommunityToolkit.Mvvm)
│       ├── Themes/                 # Design System (Colors, Typography, Controls)
│       ├── Converters/             # Value Converters
│       └── Resources/              # Images, Fonts
```

## التقنيات المستخدمة

| التقنية | الاستخدام |
|---------|-----------|
| **.NET 8** | إطار العمل الأساسي |
| **WPF** | واجهة المستخدم (UI) |
| **CommunityToolkit.Mvvm** | نمط MVVM (Source Generators) |
| **Entity Framework Core 8** | ORM + SQLite |
| **Clean Architecture** | هيكلية المشروع |
| **Dependency Injection** | إدارة التبعيات |
| **LiveCharts2** | الرسوم البيانية التفاعلية |

## الهوية البصرية (Design System)

- **الخلفية:** `#F8FAFC` — رمادي لؤلؤي فاتح
- **اللون الأساسي:** `#064E3B` — أخضر ملكي داكن (Forest Green)
- **اللون الثانوي:** `#D4AF37` — ذهبي هادئ (Soft Gold)
- **النجاح:** `#10B981` · **الخطر:** `#EF4444`
- **الخط:** Tajawal (عربي) / Segoe UI (لاتيني)
- **الزوايا:** CornerRadius 12-20px
- **الظلال:** Soft Drop Shadows (floating effect)

## الأقسام والشاشات

1. **شاشة البداية (Splash Screen)** — تأثير Fade-in مع Spinner أنيق
2. **تسجيل الدخول (Login)** — Split Screen + دعم PIN سريع
3. **لوحة القيادة (Dashboard)** — كروت ملخص + رسم بياني أسبوعي + آخر الفواتير
4. **نقطة البيع (POS)** — كتالوج بصري + سلة + نافذة دفع (F1 للدفع السريع)
5. **إدارة المخزون (Inventory)** — DataGrid عصري + لوحة جانبية للإضافة/التعديل
6. **العملاء (Customers)** — بطاقات اتصال + أرصدة
7. **الموردين (Suppliers)** — بطاقات + إدارة المشتريات
8. **التقارير (Reports)** — مؤشرات بصرية + تصدير Excel
9. **الإعدادات (Settings)** — تبويبات Win11 + Toggle Switches للصلاحيات

## اختصارات لوحة المفاتيح

| الاختصار | الوظيفة |
|----------|---------|
| `F1` | دفع سريع (في شاشة POS) |
| `F2` | فاتورة جديدة / فتح POS |
| `F4` | فتح المخزون |
| `Esc` | إغلاق النوافذ المنبثقة |

## التشغيل

### المتطلبات
- .NET 8 SDK
- Windows 10/11

### البناء والتشغيل
```bash
dotnet restore
dotnet build
dotnet run --project src/BadrAlDeen.WPF
```

### بيانات الدخول الافتراضية
| المستخدم | كلمة المرور | PIN |
|----------|-------------|-----|
| admin | admin | 1234 |
| cashier | 1234 | 5678 |

## قاعدة البيانات

يتم استخدام **SQLite** بشكل افتراضي (ملف محلي). قاعدة البيانات تُنشأ تلقائياً مع بيانات تجريبية عند أول تشغيل. يمكن التحويل لـ SQL Server بتعديل `ConnectionString` في `App.xaml.cs`.

## الترخيص

خاص — محمصة بدر الدين © 2024
