using System;
using System.Windows.Forms;

namespace StudentCourseTracker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnTestCourses_Click(object sender, EventArgs e)
        {
            try
            {
                var auth = new StudentCourseTracker.Services.FirebaseAuthService(
                    StudentCourseTracker.Helpers.AppConfig.FirebaseWebApiKey);

                string token = await auth.SignInAnonymouslyAsync();

                var service = new StudentCourseTracker.Services.FirebaseFirestoreService();
                var courses = await service.GetCoursesAsync(token);

                if (courses.Count == 0)
                {
                    MessageBox.Show("Firestore'da ders bulunamadı.", "Bilgi");
                    return;
                }

                string mesaj = "";
                int max = Math.Min(5, courses.Count);
                for (int i = 0; i < max; i++)
                    mesaj += $"{i + 1}) {courses[i]}\n";

                MessageBox.Show(mesaj, "Dersler");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata:\n" + ex.Message, "Hata");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnOpenCourses_Click(object sender, EventArgs e)
        {
            new StudentCourseTracker.Forms.FrmCourses().ShowDialog();
        }
    }
}
