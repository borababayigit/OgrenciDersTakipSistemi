namespace StudentCourseTracker.Models
{
    public class Assignment : BaseEntity
    {
        public string StudentId { get; set; }
        public string StudentName { get; set; }

        public string CourseId { get; set; }
        public string CourseName { get; set; }

        public int Credit { get; set; }

        public override string ToString()
        {
            return $"{StudentName} -> {CourseName}";
        }
    }
}
