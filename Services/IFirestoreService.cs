using System.Collections.Generic;
using System.Threading.Tasks;
using StudentCourseTracker.Models;

namespace StudentCourseTracker.Services
{
    public interface IFirestoreService
    {
        Task<List<Course>> GetCoursesAsync(string idToken);
        Task<string> AddCourseAsync(string idToken, Course course);
        Task UpdateCourseAsync(string idToken, Course course);
        Task DeleteCourseAsync(string idToken, string courseId);

        Task<List<Student>> GetStudentsAsync(string idToken);
        Task<string> AddStudentAsync(string idToken, Student s);
        Task UpdateStudentAsync(string idToken, Student s);
        Task DeleteStudentAsync(string idToken, string studentId);

        Task<string> AddAssignmentAsync(string idToken, Assignment a);
        Task<List<Assignment>> GetAssignmentsAsync(string idToken);
        Task DeleteAssignmentAsync(string idToken, string assignmentId);
    }
}
