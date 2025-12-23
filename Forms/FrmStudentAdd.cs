using System;
using System.Windows.Forms;
using StudentCourseTracker.Helpers;
using StudentCourseTracker.Models;
using StudentCourseTracker.Services;

namespace StudentCourseTracker.Forms
{
    public partial class FrmStudentAdd : Form
    {
        private readonly FirebaseAuthService _auth;
        private readonly IFirestoreService _service;

        private readonly bool _isEdit;
        private readonly string _editId;

        public Student CreatedStudent { get; private set; }

       
        public FrmStudentAdd()
        {
            InitializeComponent();

            _auth = new FirebaseAuthService(AppConfig.FirebaseWebApiKey);
            _service = new FirebaseFirestoreService();

            this.Text = "Öğrenci Ekle";
            btnSave.Text = "Kaydet";
        }

        
        public FrmStudentAdd(Student s) : this()
        {
            if (s == null) return;

            _isEdit = true;
            _editId = s.Id;

            txtFullName.Text = s.FullName;
            txtStudentNo.Text = s.StudentNo;

            this.Text = "Öğrenci Güncelle";
            btnSave.Text = "Güncelle";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string studentNo = txtStudentNo.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Ad Soyad boş olamaz.", "Uyarı");
                return;
            }

            if (string.IsNullOrWhiteSpace(studentNo))
            {
                MessageBox.Show("Öğrenci No boş olamaz.", "Uyarı");
                return;
            }

            try
            {
                btnSave.Enabled = false;

                string token = await _auth.SignInAnonymouslyAsync();

                var student = new Student
                {
                    FullName = fullName,
                    StudentNo = studentNo
                };

                if (_isEdit)
                {
                    student.Id = _editId;
                    await _service.UpdateStudentAsync(token, student);
                }
                else
                {
                    string newId = await _service.AddStudentAsync(token, student);
                    student.Id = newId;
                }

                CreatedStudent = student;

                MessageBox.Show(_isEdit ? "Öğrenci güncellendi." : "Öğrenci eklendi.", "Bilgi");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem başarısız:\n" + ex.Message, "Hata");
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }

        private void FrmStudentAdd_Load(object sender, EventArgs e)
        {

        }
    }
}
