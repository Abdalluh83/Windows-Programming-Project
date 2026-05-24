namespace WindowsProgramming.Models
{
    public class Trainee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Address { get; set; }
        public int Grade { get; set; }
        public int DepartmentId { get; set; }

        // Foreign Keys
        public Department Department { get; set; }

        // Navigation Properties
        public ICollection<CourseResult> CourseResults { get; set; } = new List<CourseResult>();
    }
}
