# 🛡️ Takid — Guard Management System API

<div align="center">


**نظام متكامل لإدارة حراس الأمن — تتبع الحضور، جدولة الشيفتات، وإدارة المواقع**

</div>

---

## 📋 نظرة عامة

**Takid** هو نظام Backend متكامل لإدارة شركات الأمن والحراسة. يتيح النظام للمؤسسات إدارة حراس الأمن، تعيينهم على المواقع المختلفة، جدولة الشيفتات، وتتبع الحضور بدقة عبر GPS.

### المشكلة التي يحلها
شركات الأمن تحتاج إلى نظام مركزي يمكّنها من:
- معرفة من يعمل أين ومتى
- التحقق من حضور الحراس فعلياً في المواقع المطلوبة
- منع تعارض الشيفتات
- استخراج تقارير الحضور والغياب

---

## ✨ المميزات الرئيسية

| الميزة | التفاصيل |
|--------|---------|
| 👮 إدارة الحراس | إضافة، تعديل، تعطيل الحراس مع Pagination وSearch |
| 🏢 إدارة المواقع | إدارة مواقع العمل مع إحداثيات GPS |
| 📅 جدولة الشيفتات | تعيين الحراس على الشيفتات مع كشف التعارض أوتوماتيك |
| ✅ تتبع الحضور | Check-in/Check-out مع التحقق من الموقع الجغرافي (500م) |
| 📊 التقارير | تقارير الحضور مفلترة بالتاريخ والحارس والموقع |
| 🔐 الأمان | JWT Authentication مع Role-Based Authorization |

---

## 🏗️ Architecture

البروجكت مبني على **Onion Architecture** مع تقسيم واضح للمسؤوليات:

```
Takid Solution
├── Takid.Core           ← قلب النظام (Entities, Interfaces, Specifications)
├── Takid.Repository     ← طبقة البيانات (EF Core, DbContexts, Repositories)
├── Takid.Services       ← Business Logic (Token Service)
├── Takid.APIs           ← واجهة API (Controllers, DTOs, Middlewares)
└── Takid.Tests          ← Unit Tests
```

### طبقات النظام

#### 🔵 Takid.Core
القلب النابض للنظام — لا يعتمد على أي شيء خارجي.
- **Entities**: `Guard`, `Site`, `ShiftAssignment`, `AttendanceRecord`, `AppUser`
- **Repositories.Contract**: `IGenericRepository<T>` — Generic interface للـ Repository
- **Specifications.Contract**: `ISpecifications<T>`, `BaseSpecifications<T>` وكل الـ Specs
- **Services.Interfaces**: `ITokenService`
- **IUnitOfWork**: Contract للـ Unit of Work

#### 🟢 Takid.Repository
طبقة التنفيذ — تتكلم مع الـ Database مباشرةً.
- **TakidDbContext**: Main Database للـ Guards, Sites, Shifts, Attendance
- **AppIdentityDbContext**: Identity Database منفصل للـ Users والـ Roles
- **GenericRepository**: تنفيذ `IGenericRepository<T>` مع دعم الـ Specifications
- **SpecificationEvaluator**: يحوّل الـ Spec لـ LINQ Query
- **UnitOfWork**: يجمع كل الـ Repositories في Transaction واحدة
- **DataSeed**: بيانات تجريبية (5 حراس، 3 مواقع، 10 شيفتات)

#### 🟡 Takid.Services
Business Logic منفصل عن الـ API.
- **TokenService**: إنشاء JWT Tokens مع Claims

#### 🔴 Takid.APIs
الواجهة مع العالم الخارجي.
- **Controllers**: AccountController, GuardsController, SitesController, ShiftsController, AttendanceController
- **DTOs**: كل Request/Response models
- **Helpers**: AutoMapper MappingProfile, Pagination
- **Middlewares**: ExceptionMiddleware للـ Global Error Handling
- **Errors**: Consistent API Response format

---

## 🎯 Design Patterns المستخدمة

### 1. Specification Pattern
بدل ما تكتب Query مباشرةً في الـ Repository، بتعمل Spec class منفصل:

كل Spec بتحدد: الـ Filter، الـ Includes، الـ Sorting، والـ Pagination.

```

### 2. Generic Repository
Repository واحد يخدم كل الـ Entities:

```

### 3. Unit of Work
يضمن إن كل العمليات تتم في Transaction واحدة:

---

### 4. Separated Identity Database
قاعدتا بيانات منفصلتان:
- `TakidDb` — بيانات النظام (حراس، مواقع، شيفتات)
- `TakidIdentityDb` — بيانات المستخدمين والـ Roles

---

## 🛠️ التكنولوجيا المستخدمة

| التكنولوجيا | الإصدار | الاستخدام |
|------------|---------|----------|
| ASP.NET Core | 8.0 | Web API Framework |
| Entity Framework Core | 8.0.24 | ORM للتعامل مع الـ Database |
| SQL Server | 2022 | قاعدة البيانات |
| ASP.NET Core Identity | 8.0.24 | إدارة المستخدمين والـ Roles |
| JWT Bearer | 8.0.24 | Authentication |
| AutoMapper | 13.0.1 | تحويل Entities لـ DTOs |
| FluentValidation | 11.3.0 | Validation |
| Swagger/OpenAPI | 6.6.2 | توثيق الـ API |
| xUnit | 2.8.1 | Unit Testing |
| Moq | 4.20.70 | Mocking في الـ Tests |

---

## 📡 API Endpoints

### 🔑 Auth
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/account/login` | تسجيل الدخول والحصول على Token | Public |
| POST | `/api/account/register` | إنشاء مستخدم جديد | Public |

### 👮 Guards
| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| GET | `/api/guards` | قائمة الحراس مع Pagination وSearch | Any |
| GET | `/api/guards/{id}` | تفاصيل حارس مع شيفتاته | Any |
| POST | `/api/guards` | إضافة حارس جديد | Admin |
| PUT | `/api/guards/{id}` | تعديل بيانات حارس | Admin |
| DELETE | `/api/guards/{id}` | تعطيل حارس (Soft Delete) | Admin |

### 🏢 Sites
| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| GET | `/api/sites` | قائمة المواقع (فلترة بالمدينة) | Any |
| POST | `/api/sites` | إضافة موقع جديد | Admin |

### 📅 Shifts
| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| POST | `/api/shifts` | إنشاء شيفت جديد مع كشف التعارض | Admin |
| GET | `/api/shifts/guard/{id}` | شيفتات حارس معين (فلترة بالتاريخ) | Any |

### ✅ Attendance
| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| POST | `/api/attendance/checkin` | تسجيل حضور مع التحقق من GPS | Any |
| POST | `/api/attendance/checkout` | تسجيل انصراف | Any |
| GET | `/api/attendance/report` | تقرير الحضور | Admin |


---

## 👥 Default Users (Seed Data)

| Email | Password | Role |
|-------|----------|------|
| admin@takid.com | Admin@123456 | Admin |
| guard1@takid.com | Guard@123456 | Guard |
| guard2@takid.com | Guard@123456 | Guard |
| guard3@takid.com | Guard@123456 | Guard |

---

## 🗄️ Database Schema

```
Guards ──(1:N)── ShiftAssignments ──(1:1)── AttendanceRecords
                       │
Sites  ──(1:N)─────────┘
```

### Seed Data المضاف تلقائياً
- **3 مواقع**: مجمع الرياض التجاري، مستشفى المملكة، برج جدة
- **5 حراس**: حراس سعوديون بأرقام هوية وبيانات واقعية
- **10 شيفتات**: موزعة على المواقع الثلاثة
- **سجلات حضور**: للشيفتات المكتملة

---

## 🧪 Unit Tests

```bash
dotnet test
```

الـ Tests تغطي:
- كشف تعارض الشيفتات (Shift Conflict Detection)
- التحقق من المسافة الجغرافية (GPS Proximity Validation)
- صحة رقم الهوية الوطنية
- حالة الحارس الافتراضية
- حساب ساعات العمل

---

## 📁 هيكل المشروع

```
Takid/
├── Takid.Core/
│   ├── Entities/
│   │   ├── Identity/AppUser.cs
│   │   ├── Guard.cs
│   │   ├── Site.cs
│   │   ├── ShiftAssignment.cs
│   │   └── AttendanceRecord.cs
│   ├── Repositories.Contract/
│   │   └── IGenericRepository.cs
│   ├── Services.Interfaces/
│   │   └── ITokenService.cs
│   ├── Specifications.Contract/
│   │   ├── BaseSpecifications.cs
│   │   ├── GuardSpecs/
│   │   ├── ShiftSpecs/
│   │   ├── SiteSpecs/
│   │   └── AttendanceSpecs/
│   └── IUnitOfWork.cs
│
├── Takid.Repository/
│   ├── Data/
│   │   ├── Configurations/
│   │   ├── DataSeed/
│   │   ├── Migrations/
│   │   └── TakidDbContext.cs
│   ├── Identity/
│   │   ├── DataSeed/
│   │   ├── Migrations/
│   │   └── AppIdentityDbContext.cs
│   ├── Repositories/
│   │   └── GenericRepository.cs
│   ├── Specifications/
│   │   └── SpecificationEvaluator.cs
│   └── UnitOfWork.cs
│
├── Takid.Services/
│   └── TokenService/
│       └── TokenService.cs
│
├── Takid.APIs/
│   ├── Controllers/
│   ├── Dtos/
│   ├── Errors/
│   ├── Helpers/
│   ├── Middlewares/
│   ├── WebApplicationBuilder/Services/
│   └── Program.cs
│
└── Takid.Tests/
    └── TakidTests.cs
```

---

## 🔒 Security Features

- **JWT Authentication** مع expiry
- **Role-Based Authorization** — Admin و Guard
- **GPS Proximity Check** — الحارس لازم يكون في نطاق 500م من الموقع
- **Soft Delete** — الحراس مش بيتحذفوا، بيتعطّلوا
- **NationalId Uniqueness** — منع التكرار على مستوى الـ Database

---

