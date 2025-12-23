namespace StudentCourseTracker.Models
{
    public class Student : BaseEntity
    {
        public string FullName { get; set; }
        public string StudentNo { get; set; }

        public override string ToString()
        {
            return $"{FullName} ({StudentNo})";
        }
    }
}
