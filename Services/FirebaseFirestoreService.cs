using Newtonsoft.Json.Linq;
using StudentCourseTracker.Helpers;
using StudentCourseTracker.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace StudentCourseTracker.Services
{
    public class FirebaseFirestoreService : IFirestoreService
    {
        private static readonly HttpClient _http = new HttpClient();

        private string BaseUrl =>
            "https://firestore.googleapis.com/v1/projects/" + AppConfig.FirebaseProjectId +
            "/databases/(default)/documents";

        public async Task<List<Course>> GetCoursesAsync(string idToken)
        {
            var result = new List<Course>();

            var req = new HttpRequestMessage(HttpMethod.Get, BaseUrl + "/courses");
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", idToken);

            var response = await _http.SendAsync(req);

            if (!response.IsSuccessStatusCode)
            {
                string detay = await response.Content.ReadAsStringAsync();
                throw new Exception("Firestore hata: " + response.StatusCode + "\n" + detay);
            }

            var json = await response.Content.ReadAsStringAsync();
            var obj = JObject.Parse(json);

            var docs = obj["documents"];
            if (docs == null) return result;

            foreach (var d in docs)
            {
                string fullName = (string)d["name"] ?? "";
                string docId = fullName.Substring(fullName.LastIndexOf('/') + 1);

                var fields = d["fields"];
                string name = GetString(fields, "name");
                string instructor = GetString(fields, "instructor");
                int credit = GetInt(fields, "credit");

                result.Add(new Course
                {
                    Id = docId,
                    Name = string.IsNullOrWhiteSpace(name) ? "İsimsiz Ders" : name,
                    Instructor = instructor,
                    Credit = credit
                });
            }

            return result;
        }

        public async Task<string> AddCourseAsync(string idToken, Course course)
        {
            if (course == null) throw new ArgumentNullException(nameof(course));

            var url = BaseUrl + "/courses";

            var body = new JObject(
                new JProperty("fields",
                    new JObject(
                        new JProperty("name", new JObject(new JProperty("stringValue", course.Name ?? ""))),
                        new JProperty("instructor", new JObject(new JProperty("stringValue", course.Instructor ?? ""))),
                        new JProperty("credit", new JObject(new JProperty("integerValue", course.Credit.ToString())))
                    )
                )
            );

            var req = new HttpRequestMessage(HttpMethod.Post, url);
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", idToken);

            req.Content = new StringContent(body.ToString(), System.Text.Encoding.UTF8, "application/json");

            var response = await _http.SendAsync(req);

            if (!response.IsSuccessStatusCode)
            {
                string detay = await response.Content.ReadAsStringAsync();
                throw new Exception("Firestore hata: " + response.StatusCode + "\n" + detay);
            }

            var json = await response.Content.ReadAsStringAsync();
            var obj = JObject.Parse(json);

            string fullName = (string)obj["name"] ?? "";
            return fullName.Substring(fullName.LastIndexOf('/') + 1);
        }

        public async Task UpdateCourseAsync(string idToken, Course course)
        {
            if (course == null) throw new ArgumentNullException(nameof(course));
            if (string.IsNullOrWhiteSpace(course.Id))
                throw new Exception("Güncellenecek dersin Id değeri boş olamaz.");

            var url = BaseUrl + "/courses/" + course.Id
                + "?updateMask.fieldPaths=name&updateMask.fieldPaths=instructor&updateMask.fieldPaths=credit";

            var body = new JObject(
                new JProperty("fields",
                    new JObject(
                        new JProperty("name", new JObject(new JProperty("stringValue", course.Name ?? ""))),
                        new JProperty("instructor", new JObject(new JProperty("stringValue", course.Instructor ?? ""))),
                        new JProperty("credit", new JObject(new JProperty("integerValue", course.Credit.ToString())))
                    )
                )
            );

            var req = new HttpRequestMessage(new HttpMethod("PATCH"), url);
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", idToken);

            req.Content = new StringContent(body.ToString(), System.Text.Encoding.UTF8, "application/json");

            var response = await _http.SendAsync(req);

            if (!response.IsSuccessStatusCode)
            {
                string detay = await response.Content.ReadAsStringAsync();
                throw new Exception("Firestore hata: " + response.StatusCode + "\n" + detay);
            }
        }

        public async Task DeleteCourseAsync(string idToken, string courseId)
        {
            if (string.IsNullOrWhiteSpace(courseId))
                throw new Exception("Silinecek ders id boş olamaz.");

            var url = BaseUrl + "/courses/" + courseId;

            var req = new HttpRequestMessage(HttpMethod.Delete, url);
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", idToken);

            var response = await _http.SendAsync(req);

            if (!response.IsSuccessStatusCode)
            {
                string detay = await response.Content.ReadAsStringAsync();
                throw new Exception("Firestore hata: " + response.StatusCode + "\n" + detay);
            }
        }

        public async Task<List<Student>> GetStudentsAsync(string idToken)
        {
            var result = new List<Student>();

            var req = new HttpRequestMessage(HttpMethod.Get, BaseUrl + "/students");
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", idToken);

            var response = await _http.SendAsync(req);

            if (!response.IsSuccessStatusCode)
            {
                string detay = await response.Content.ReadAsStringAsync();
                throw new Exception("Firestore hata: " + response.StatusCode + "\n" + detay);
            }

            var json = await response.Content.ReadAsStringAsync();
            var obj = JObject.Parse(json);

            var docs = obj["documents"];
            if (docs == null) return result;

            foreach (var d in docs)
            {
                string fullName = (string)d["name"] ?? "";
                string docId = fullName.Substring(fullName.LastIndexOf('/') + 1);

                var fields = d["fields"];
                string fullNameField = GetString(fields, "fullName");
                string studentNo = GetString(fields, "studentNo");

                result.Add(new Student
                {
                    Id = docId,
                    FullName = string.IsNullOrWhiteSpace(fullNameField) ? "İsimsiz Öğrenci" : fullNameField,
                    StudentNo = studentNo
                });
            }

            return result;
        }

        public async Task<string> AddStudentAsync(string idToken, Student s)
        {
            if (s == null) throw new ArgumentNullException(nameof(s));

            var url = BaseUrl + "/students";

            var body = new JObject(
                new JProperty("fields",
                    new JObject(
                        new JProperty("fullName", new JObject(new JProperty("stringValue", s.FullName ?? ""))),
                        new JProperty("studentNo", new JObject(new JProperty("stringValue", s.StudentNo ?? "")))
                    )
                )
            );

            var req = new HttpRequestMessage(HttpMethod.Post, url);
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", idToken);

            req.Content = new StringContent(body.ToString(), System.Text.Encoding.UTF8, "application/json");

            var response = await _http.SendAsync(req);

            if (!response.IsSuccessStatusCode)
            {
                string detay = await response.Content.ReadAsStringAsync();
                throw new Exception("Firestore hata: " + response.StatusCode + "\n" + detay);
            }

            var json = await response.Content.ReadAsStringAsync();
            var obj = JObject.Parse(json);

            string fullName = (string)obj["name"] ?? "";
            return fullName.Substring(fullName.LastIndexOf('/') + 1);
        }

        public async Task UpdateStudentAsync(string idToken, Student s)
        {
            if (s == null) throw new ArgumentNullException(nameof(s));
            if (string.IsNullOrWhiteSpace(s.Id)) throw new Exception("Öğrenci Id boş olamaz.");

            var url = BaseUrl + "/students/" + s.Id
                + "?updateMask.fieldPaths=fullName&updateMask.fieldPaths=studentNo";

            var body = new JObject(
                new JProperty("fields",
                    new JObject(
                        new JProperty("fullName", new JObject(new JProperty("stringValue", s.FullName ?? ""))),
                        new JProperty("studentNo", new JObject(new JProperty("stringValue", s.StudentNo ?? "")))
                    )
                )
            );

            var req = new HttpRequestMessage(new HttpMethod("PATCH"), url);
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", idToken);

            req.Content = new StringContent(body.ToString(), System.Text.Encoding.UTF8, "application/json");

            var response = await _http.SendAsync(req);

            if (!response.IsSuccessStatusCode)
            {
                string detay = await response.Content.ReadAsStringAsync();
                throw new Exception("Firestore hata: " + response.StatusCode + "\n" + detay);
            }
        }

        public async Task DeleteStudentAsync(string idToken, string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
                throw new Exception("Silinecek öğrenci id boş olamaz.");

            var url = BaseUrl + "/students/" + studentId;

            var req = new HttpRequestMessage(HttpMethod.Delete, url);
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", idToken);

            var response = await _http.SendAsync(req);

            if (!response.IsSuccessStatusCode)
            {
                string detay = await response.Content.ReadAsStringAsync();
                throw new Exception("Firestore hata: " + response.StatusCode + "\n" + detay);
            }
        }

        public async Task<string> AddAssignmentAsync(string idToken, Assignment a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));

            var url = BaseUrl + "/assignments";

            var body = new JObject(
                new JProperty("fields",
                    new JObject(
                        new JProperty("studentId", new JObject(new JProperty("stringValue", a.StudentId ?? ""))),
                        new JProperty("studentName", new JObject(new JProperty("stringValue", a.StudentName ?? ""))),
                        new JProperty("courseId", new JObject(new JProperty("stringValue", a.CourseId ?? ""))),
                        new JProperty("courseName", new JObject(new JProperty("stringValue", a.CourseName ?? ""))),
                        new JProperty("credit", new JObject(new JProperty("integerValue", a.Credit.ToString())))
                    )
                )
            );

            var req = new HttpRequestMessage(HttpMethod.Post, url);
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", idToken);

            req.Content = new StringContent(body.ToString(), System.Text.Encoding.UTF8, "application/json");

            var response = await _http.SendAsync(req);

            if (!response.IsSuccessStatusCode)
            {
                string detay = await response.Content.ReadAsStringAsync();
                throw new Exception("Firestore hata: " + response.StatusCode + "\n" + detay);
            }

            var json = await response.Content.ReadAsStringAsync();
            var obj = JObject.Parse(json);

            string fullName = (string)obj["name"] ?? "";
            return fullName.Substring(fullName.LastIndexOf('/') + 1);
        }

        public async Task<List<Assignment>> GetAssignmentsAsync(string idToken)
        {
            var result = new List<Assignment>();

            var req = new HttpRequestMessage(HttpMethod.Get, BaseUrl + "/assignments");
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", idToken);

            var response = await _http.SendAsync(req);

            if (!response.IsSuccessStatusCode)
            {
                string detay = await response.Content.ReadAsStringAsync();
                throw new Exception("Firestore hata: " + response.StatusCode + "\n" + detay);
            }

            var json = await response.Content.ReadAsStringAsync();
            var obj = JObject.Parse(json);

            var docs = obj["documents"];
            if (docs == null) return result;

            foreach (var d in docs)
            {
                string fullName = (string)d["name"] ?? "";
                string docId = fullName.Substring(fullName.LastIndexOf('/') + 1);

                var fields = d["fields"];

                result.Add(new Assignment
                {
                    Id = docId,
                    StudentId = GetString(fields, "studentId"),
                    StudentName = GetString(fields, "studentName"),
                    CourseId = GetString(fields, "courseId"),
                    CourseName = GetString(fields, "courseName"),
                    Credit = GetInt(fields, "credit")
                });
            }

            return result;
        }

        public async Task DeleteAssignmentAsync(string idToken, string assignmentId)
        {
            if (string.IsNullOrWhiteSpace(assignmentId))
                throw new Exception("Silinecek atama id boş olamaz.");

            var url = BaseUrl + "/assignments/" + assignmentId;

            var req = new HttpRequestMessage(HttpMethod.Delete, url);
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", idToken);

            var response = await _http.SendAsync(req);

            if (!response.IsSuccessStatusCode)
            {
                string detay = await response.Content.ReadAsStringAsync();
                throw new Exception("Firestore hata: " + response.StatusCode + "\n" + detay);
            }
        }

        private string GetString(JToken fields, string key)
        {
            if (fields == null) return "";
            var token = fields[key];
            if (token == null) return "";
            return (string)token["stringValue"] ?? "";
        }

        private int GetInt(JToken fields, string key)
        {
            if (fields == null) return 0;
            var token = fields[key];
            if (token == null) return 0;

            string s = (string)token["integerValue"];
            int n;
            return int.TryParse(s, out n) ? n : 0;
        }
    }
}
