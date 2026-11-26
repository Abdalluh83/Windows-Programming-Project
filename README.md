# Windows Programming Final Project (ASP.NET Core MVC)

**A management web app built with ASP.NET Core MVC and SQL Server: departments, instructors, trainees and courses, with navigation, search and add/edit forms. Bootstrap 5 UI with Arabic (RTL) support.**

Final project for the Windows Programming course, Borg El Arab Technological University. It combines four course assignments into one application.

| | |
|---|---|
| Framework | ASP.NET Core MVC (.NET 6+) |
| Language | C# |
| Database | SQL Server with Entity Framework Core |
| UI | Razor views, Bootstrap 5 |
| Features | Navigation between tables, strongly typed views, search by name, add/edit forms for all tables |

**How to run:** install the .NET SDK and SQL Server, run `Database_Setup.sql`, then `dotnet restore` and `dotnet run`. Full steps are below in Arabic.

*(English summary above. The detailed Arabic documentation follows.)*

---

# 📚 Windows Programming Final Project
## جامعة برج العرب التكنولوجية - كلية تكنولوجيا الصناعة والطاقة

---

## 📋 مقدمة
هذا المشروع يجمع جميع الـ Assignments الأربعة في مشروع واحد متكامل:
- ✅ **Assignment 1**: Navigation بين الجداول (Products)
- ✅ **Assignment 2**: Database + Strong Type Views (Instructor/Department)
- ✅ **Assignment 3**: Search بالاسم (Instructor Search)
- ✅ **Assignment 4**: Add/Edit Forms (All Tables)

---

## 🏗️ Project Structure

```
WindowsProgrammingProject/
├── Models/                    # Data Models
│   ├── Department.cs
│   ├── Instructor.cs
│   ├── Trainee.cs
│   ├── Course.cs
│   ├── CourseResult.cs
│   └── Product.cs
│
├── Controllers/               # Controllers
│   ├── HomeController.cs
│   ├── InstructorController.cs
│   ├── DepartmentController.cs
│   ├── TraineeController.cs
│   ├── CourseController.cs
│   └── ProductController.cs
│
├── Views/                     # Razor Views
│   ├── Shared/
│   │   └── _Layout.cshtml
│   ├── Home/
│   ├── Instructor/
│   ├── Department/
│   ├── Trainee/
│   ├── Course/
│   └── Product/
│
├── Data/                      # Database Context
│   └── ApplicationDbContext.cs
│
├── appsettings.json          # Configuration
├── Program.cs                # Startup
├── Database_Setup.sql        # SQL Scripts
└── WindowsProgramming.csproj  # Project File
```

---

## 🚀 متطلبات التشغيل

- **.NET 6.0 SDK** أو أعلى
- **SQL Server** (Express أو كامل)
- **Visual Studio 2022** أو **VS Code**

### تثبيت .NET SDK:
```bash
# تحميل من: https://dotnet.microsoft.com/download
```

### تثبيت SQL Server:
```bash
# تحميل من: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
```

---

## 🔧 خطوات التشغيل

### 1️⃣ استنساخ/فك المشروع
```bash
cd WindowsProgrammingProject
```

### 2️⃣ استعادة NuGet Packages
```bash
dotnet restore
```

### 3️⃣ إنشاء قاعدة البيانات

#### الطريقة الأولى: SQL Server Management Studio
1. افتح **SQL Server Management Studio**
2. اتصل بـ SQL Server الخاص بك
3. اضغط **New Query**
4. انسخ محتوى ملف `Database_Setup.sql`
5. اضغط **Execute**

#### الطريقة الثانية: Command Line
```bash
sqlcmd -S . -U sa -P YourPassword -i Database_Setup.sql
```

### 4️⃣ تحديث Connection String (اختياري)

في ملف `appsettings.json`:
```json
"ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=WindowsProgrammingDB;Trusted_Connection=True;MultipleActiveResultSets=true;"
}
```

إذا كنت تستخدم authentication مختلف:
```json
"DefaultConnection": "Server=YOUR_SERVER;Database=WindowsProgrammingDB;User Id=sa;Password=YourPassword;"
```

### 5️⃣ تشغيل المشروع

```bash
dotnet run
```

أو عبر Visual Studio:
- اضغط **F5** أو **Debug** > **Start Debugging**

### 6️⃣ الوصول للتطبيق

افتح المتصفح واذهب إلى:
```
https://localhost:7000
http://localhost:5000
```

---

## 📱 المميزات الرئيسية

### 🏠 الصفحة الرئيسية
- عرض جميع الأقسام الرئيسية
- تصميم احترافي مع Bootstrap

### 👨‍🏫 إدارة المدرسين (Assignment 2 & 3 & 4)
- ✅ عرض قائمة المدرسين
- ✅ البحث عن مدرس بالاسم (Assignment 3)
- ✅ عرض تفاصيل مدرس
- ✅ إضافة مدرس جديد (Assignment 4)
- ✅ تعديل بيانات مدرس
- ✅ حذف مدرس

### 🏢 إدارة الأقسام (Assignment 4)
- إضافة/تعديل/حذف أقسام
- عرض معلومات القسم والمدير

### 👨‍🎓 إدارة الطلاب (Assignment 4)
- إضافة/تعديل/حذف طلاب
- ربط الطالب بالقسم

### 📚 إدارة المقررات (Assignment 4)
- إدارة كاملة للمقررات
- ربط المقرر بالقسم

### 🛒 المنتجات (Assignment 1)
- عرض قائمة المنتجات
- عرض تفاصيل المنتج
- Navigation بين الجداول

---

## 🔍 تفاصيل الـ Database

### الجداول:
1. **Departments** - الأقسام
2. **Instructors** - المدرسون
3. **Trainees** - الطلاب
4. **Courses** - المقررات
5. **CourseResults** - نتائج المقررات
6. **Products** - المنتجات (Assignment 1)

### العلاقات:
- Department ← → Instructor (Many to One)
- Department ← → Trainee (Many to One)
- Department ← → Course (Many to One)
- Course ← → Instructor (One to Many)
- Course ← → CourseResult (One to Many)
- Trainee ← → CourseResult (One to Many)

---

## 📝 البيانات الأولية

تم إدراج بيانات تجريبية:

### الأقسام:
- قسم تكنولوجيا المعلومات
- قسم الهندسة الكهربائية
- قسم الهندسة الميكانيكية

### المدرسون:
- د. رضوى رادي (Windows Programming)
- أ. محمد عبدالله (Web Development)
- أ. أمل حسن (Database Design)
- أ. عمر السيد (Electrical Circuits)

### الطلاب:
- أحمد محمد، فاطمة علي، محمود سالم، نور هاني

### المقررات:
- Windows Programming، Web Development، Database Design، Electrical Circuits

### المنتجات:
- Laptop، Mouse، Keyboard، Monitor، USB Hub

---

## 🎥 تسجيل الفيديو

### ما يجب تغطيته في الفيديو (10 دقائق):

1. **الصفحة الرئيسية** (30 ثانية)
   - عرض الشاشة الرئيسية

2. **إدارة المدرسين** (3 دقائق)
   - عرض القائمة
   - البحث عن مدرس (Assignment 3)
   - عرض التفاصيل
   - إضافة/تعديل

3. **إدارة الأقسام** (2 دقيقة)
   - عرض القائمة
   - إضافة/تعديل

4. **إدارة الطلاب والمقررات** (2 دقيقة)
   - عرض القوائم
   - العمليات الأساسية

5. **المنتجات (Assignment 1)** (1.5 دقيقة)
   - عرض قائمة المنتجات
   - عرض التفاصيل
   - Navigation

6. **شرح الكود** (1.5 دقيقة)
   - العلاقات بين الجداول
   - Controllers و Views

---

## 🐛 استكشاف الأخطاء

### المشكلة: "Cannot connect to database"
**الحل:**
```bash
# تحقق من SQL Server
sqlcmd -S . -Q "SELECT @@VERSION"

# تحقق من Connection String
# في appsettings.json
```

### المشكلة: "Port already in use"
**الحل:**
```bash
# تغيير Port في launchSettings.json
# أو قتل العملية
netstat -ano | findstr :5000
taskkill /PID <PID> /F
```

### المشكلة: "Entity Framework error"
**الحل:**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## 📞 معلومات المقرر

- **المادة:** Windows Programming
- **الفصل:** الفصل الثاني 2025/2026
- **المحاضرة:** د. رضوى رادي
- **الجامعة:** جامعة برج العرب التكنولوجية
- **الكلية:** كلية تكنولوجيا الصناعة والطاقة
- **القسم:** تكنولوجيا المعلومات
- **السنة:** الرابعة

---

## 💡 نصائح مهمة

✅ تأكد من تشغيل SQL Server قبل تشغيل التطبيق

✅ استخدم المتصفح Chrome أو Edge للأفضل

✅ اختبر جميع العمليات قبل تسجيل الفيديو

✅ تأكد من صحة البيانات المدخلة

✅ احفظ نسخة من الـ Code والـ Database قبل التسليم

---

## 📦 التسليم

### الملفات المطلوبة:
1. ✅ المشروع كاملاً (Source Code)
2. ✅ قاعدة البيانات (Database_Setup.sql)
3. ✅ فيديو شرح (10 دقائق)
4. ✅ رابط Google Drive للكود

### طريقة التسليم:
1. ارفع الكود على Google Drive
2. اجعل الرابط public
3. ضع الرابط في ملف PDF
4. ارفع الفيديو على YouTube أو Google Drive
5. اكتب رابط الفيديو في ملف PDF
6. ارفع PDF على الـ LMS

---

## 🎉 اكتمل المشروع! جاهز للتسليم

تم بناء المشروع بدون أي أخطاء وجاهز للتشغيل الفوري! ✨
