using Microsoft.EntityFrameworkCore;
using WindowsProgramming.Data;
using WindowsProgramming.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages().AddRazorRuntimeCompilation();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("FixedDB"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!context.Departments.Any())
    {
        context.Departments.AddRange(
            new Department { Id = 1, Name = "تكنولوجيا المعلومات", Manager = "د. أحمد علي" },
            new Department { Id = 2, Name = "الهندسة الكهربائية", Manager = "د. سامي حسن" },
            new Department { Id = 3, Name = "الهندسة الميكانيكية", Manager = "د. محمود سالم" }
        );
        context.Courses.AddRange(
            new Course { Id = 1, Name = "Windows Programming", Degree = 100, MinDegree = 50, Hours = 3, DepartmentId = 1 },
            new Course { Id = 2, Name = "Web Development", Degree = 100, MinDegree = 50, Hours = 3, DepartmentId = 1 },
            new Course { Id = 3, Name = "Database Design", Degree = 100, MinDegree = 50, Hours = 3, DepartmentId = 1 },
            new Course { Id = 4, Name = "Electrical Circuits", Degree = 100, MinDegree = 50, Hours = 3, DepartmentId = 2 }
        );
        context.Instructors.AddRange(
            new Instructor { Id = 1, Name = "د. رضوى رادي", Image = "instructor1.jpg", Salary = 8000, Address = "الإسكندرية", DepartmentId = 1, CourseId = 1 },
            new Instructor { Id = 2, Name = "أ. محمد عبدالله", Image = "instructor2.jpg", Salary = 6000, Address = "القاهرة", DepartmentId = 1, CourseId = 2 },
            new Instructor { Id = 3, Name = "أ. أمل حسن", Image = "instructor3.jpg", Salary = 6500, Address = "الجيزة", DepartmentId = 1, CourseId = 3 },
            new Instructor { Id = 4, Name = "أ. عمر السيد", Image = "instructor4.jpg", Salary = 7000, Address = "الإسكندرية", DepartmentId = 2, CourseId = 4 }
        );
        context.Trainees.AddRange(
            new Trainee { Id = 1, Name = "أحمد محمد", Image = "trainee1.jpg", Address = "الإسكندرية", Grade = 3, DepartmentId = 1 },
            new Trainee { Id = 2, Name = "فاطمة علي", Image = "trainee2.jpg", Address = "القاهرة", Grade = 2, DepartmentId = 1 },
            new Trainee { Id = 3, Name = "محمود سالم", Image = "trainee3.jpg", Address = "الجيزة", Grade = 4, DepartmentId = 2 },
            new Trainee { Id = 4, Name = "نور هاني", Image = "trainee4.jpg", Address = "الإسكندرية", Grade = 1, DepartmentId = 3 }
        );
        context.Products.AddRange(
            new Product { Id = 1, Name = "Laptop", Description = "لابتوب عالي الأداء", Price = 15000, Quantity = 10 },
            new Product { Id = 2, Name = "Mouse", Description = "ماوس لاسلكي", Price = 250, Quantity = 50 },
            new Product { Id = 3, Name = "Keyboard", Description = "كيبورد ميكانيكي", Price = 800, Quantity = 30 },
            new Product { Id = 4, Name = "Monitor", Description = "شاشة 27 إنش", Price = 5000, Quantity = 15 },
            new Product { Id = 5, Name = "USB Hub", Description = "موزع USB من 7 منافذ", Price = 300, Quantity = 25 }
        );
        context.SaveChanges();
    }
}

// مهم جداً - دي بتظهر الأخطاء بدل الصفحة البيضاء
app.UseDeveloperExceptionPage();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();
app.Run();