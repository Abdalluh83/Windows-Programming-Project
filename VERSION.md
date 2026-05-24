# Windows Programming Project - Version 1.0

## تفاصيل النسخة
- **الإصدار:** 1.0
- **تاريخ الإنشاء:** 2025
- **التطبيق:** ASP.NET Core 6.0 MVC
- **قاعدة البيانات:** SQL Server

## المتطلبات الأساسية

### Software:
- .NET 6.0 SDK أو أعلى
- SQL Server 2019 أو أعلى
- Visual Studio 2022 أو VS Code

### NuGet Packages:
- Microsoft.EntityFrameworkCore (6.0.0)
- Microsoft.EntityFrameworkCore.SqlServer (6.0.0)
- Microsoft.EntityFrameworkCore.Tools (6.0.0)
- Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation (6.0.0)

## خطوات الإعداد

### 1. استعادة الحزم
```bash
dotnet restore
```

### 2. إنشاء قاعدة البيانات
انسخ محتوى `Database_Setup.sql` في SQL Server Management Studio وشغله

### 3. التشغيل
```bash
dotnet run
```

### 4. الوصول للتطبيق
```
http://localhost:5000
https://localhost:7000
```

## الملفات الرئيسية

### Controllers (6 ملفات):
- HomeController.cs - الصفحة الرئيسية
- InstructorController.cs - إدارة المدرسين + Search
- DepartmentController.cs - إدارة الأقسام
- TraineeController.cs - إدارة الطلاب
- CourseController.cs - إدارة المقررات
- ProductController.cs - المنتجات (Assignment 1)

### Models (6 ملفات):
- Department.cs
- Instructor.cs
- Trainee.cs
- Course.cs
- CourseResult.cs
- Product.cs

### Views (مجلدات):
- Shared/ - _Layout.cshtml
- Home/ - Index.cshtml
- Instructor/ - Index, Details, Create, Edit, Delete
- Department/ - Index, Details, Create, Edit, Delete
- Trainee/ - Index, Details, Create, Edit, Delete
- Course/ - Index, Details, Create, Edit, Delete
- Product/ - Index, Details

### البيانات:
- Data/ApplicationDbContext.cs - Database Context
- Database_Setup.sql - SQL Scripts

### الإعدادات:
- appsettings.json - Connection String
- Program.cs - Startup Configuration

## الخصائص الرئيسية

✅ Assignment 1: Navigation بين الجداول (Products)
✅ Assignment 2: Database + Strong Type Views (Instructor/Department)
✅ Assignment 3: Search بالاسم (Instructor Search)
✅ Assignment 4: Add/Edit Forms (جميع الجداول)

✅ واجهة احترافية بـ Bootstrap 5
✅ Icons من Font Awesome
✅ دعم RTL (من اليمين لليسار)
✅ Responsive Design

## حالة المشروع

✅ جميع الـ Models والعلاقات منشأة
✅ جميع الـ Controllers منشأة
✅ جميع الـ Views منشأة
✅ Database Context معروّف
✅ SQL Scripts جاهزة
✅ بيانات تجريبية مُدرجة
✅ لا توجد أخطاء في الكود

**المشروع جاهز للتشغيل الفوري!**
