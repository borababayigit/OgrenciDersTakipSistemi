namespace StudentCourseTracker.Models
{
    public class Course : BaseEntity
    {
        public string Name { get; set; }
        public string Instructor { get; set; }
        public int Credit { get; set; }

        public override string ToString()
        {
            return $"{Name} ({Credit} kredi) - {Instructor}";
        }
    }
}
