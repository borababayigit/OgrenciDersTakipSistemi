using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentCourseTracker.Helpers;
using StudentCourseTracker.Models;
using StudentCourseTracker.Services;

namespace StudentCourseTracker.Forms
{
    public partial class FrmAssignments : Form
    {
        private readonly FirebaseAuthService _auth;
        private readonly IFirestoreService _service;

        public FrmAssignments()
        {
            InitializeComponent();

            _auth = new FirebaseAuthService(AppConfig.FirebaseWebApiKey);
            _service = new FirebaseFirestoreService();

            dgvAssignments.AutoGenerateColumns = true;
            dgvAssignments.ReadOnly = true;
            dgvAssignments.AllowUserToAddRows = false;
            dgvAssignments.RowHeadersVisible = false;
            dgvAssignments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAssignments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            cmbStudents.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCourses.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private async void FrmAssignments_Load(object sender, EventArgs e)
        {
            await EkraniHazirlaAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await EkraniHazirlaAsync();
        }

        private async void btnAssign_Click(object sender, EventArgs e)
        {
            await AtaAsync();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            await SilAsync();
        }

        private async Task EkraniHazirlaAsync()
        {
            try
            {
                btnRefresh.Enabled = false;
                btnAssign.Enabled = false;
                if (btnDelete != null) btnDelete.Enabled = false;

                string token = await _auth.SignInAnonymouslyAsync();

                var students = await _service.GetStudentsAsync(token);
                cmbStudents.DataSource = students;
                cmbStudents.DisplayMember = "FullName";
                cmbStudents.ValueMember = "Id";

                var courses = await _service.GetCoursesAsync(token);
                cmbCourses.DataSource = courses;
                cmbCourses.DisplayMember = "Name";
                cmbCourses.ValueMember = "Id";

                await AtamalariYukleAsync(token);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekran hazırlanamadı:\n" + ex.Message, "Hata");
            }
            finally
            {
                btnRefresh.Enabled = true;
                btnAssign.Enabled = true;
                if (btnDelete != null) btnDelete.Enabled = true;
            }
        }

        private async Task AtamalariYukleAsync(string token)
        {
            var list = await _service.GetAssignmentsAsync(token);

            dgvAssignments.DataSource = null;
            dgvAssignments.DataSource = list;

            if (dgvAssignments.Columns["Id"] != null) dgvAssignments.Columns["Id"].Visible = false;
            if (dgvAssignments.Columns["StudentId"] != null) dgvAssignments.Columns["StudentId"].Visible = false;
            if (dgvAssignments.Columns["CourseId"] != null) dgvAssignments.Columns["CourseId"].Visible = false;

            if (dgvAssignments.Columns["StudentName"] != null) dgvAssignments.Columns["StudentName"].HeaderText = "Öğrenci";
            if (dgvAssignments.Columns["CourseName"] != null) dgvAssignments.Columns["CourseName"].HeaderText = "Ders";
            if (dgvAssignments.Columns["Credit"] != null) dgvAssignments.Columns["Credit"].HeaderText = "Kredi";
        }

        private async Task AtaAsync()
        {
            if (cmbStudents.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir öğrenci seçin.", "Uyarı");
                return;
            }

            if (cmbCourses.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir ders seçin.", "Uyarı");
                return;
            }

            var student = cmbStudents.SelectedItem as Student;
            var course = cmbCourses.SelectedItem as Course;

            if (student == null || course == null)
            {
                MessageBox.Show("Seçimler okunamadı.", "Hata");
                return;
            }

            try
            {
                btnAssign.Enabled = false;

                string token = await _auth.SignInAnonymouslyAsync();

                var mevcutlar = await _service.GetAssignmentsAsync(token);
                bool zatenVar = mevcutlar.Any(x => x.StudentId == student.Id && x.CourseId == course.Id);

                if (zatenVar)
                {
                    MessageBox.Show("Bu öğrenci zaten bu derse atanmış.", "Uyarı");
                    return;
                }

                var a = new Assignment
                {
                    StudentId = student.Id,
                    StudentName = student.FullName,
                    CourseId = course.Id,
                    CourseName = course.Name,
                    Credit = course.Credit
                };

                await _service.AddAssignmentAsync(token, a);

                MessageBox.Show("Öğrenci derse başarıyla atandı.", "Bilgi");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Atama yapılamadı:\n" + ex.Message, "Hata");
            }
            finally
            {
                btnAssign.Enabled = true;
            }
        }

        private async Task SilAsync()
        {
            if (dgvAssignments.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek için bir atama seçin.", "Uyarı");
                return;
            }

            var selected = dgvAssignments.CurrentRow.DataBoundItem as Assignment;
            if (selected == null)
            {
                MessageBox.Show("Seçili atama okunamadı.", "Hata");
                return;
            }

            var confirm = MessageBox.Show(
                $"{selected.StudentName} -> {selected.CourseName}\n\nBu atamayı silmek istiyor musunuz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                if (btnDelete != null) btnDelete.Enabled = false;

                string token = await _auth.SignInAnonymouslyAsync();
                await _service.DeleteAssignmentAsync(token, selected.Id);

                await AtamalariYukleAsync(token);
                MessageBox.Show("Atama silindi.", "Bilgi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Atama silinemedi:\n" + ex.Message, "Hata");
            }
            finally
            {
                if (btnDelete != null) btnDelete.Enabled = true;
            }
        }
    }
}
