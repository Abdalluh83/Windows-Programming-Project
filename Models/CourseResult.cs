namespace WindowsProgramming.Models
{
    public class CourseResult
    {
        public int Id { get; set; }
        public int Degree { get; set; }
        public int CourseId { get; set; }
        public int TraineeId { get; set; }

        // Foreign Keys
        public Course Course { get; set; }
        public Trainee Trainee { get; set; }
    }
}
