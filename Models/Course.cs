namespace WindowsProgramming.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Degree { get; set; }
        public int MinDegree { get; set; }
        public int Hours { get; set; }
        public int DepartmentId { get; set; }

        // Foreign Keys
        public Department Department { get; set; }

        // Navigation Properties
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        public ICollection<CourseResult> CourseResults { get; set; } = new List<CourseResult>();
    }
}
