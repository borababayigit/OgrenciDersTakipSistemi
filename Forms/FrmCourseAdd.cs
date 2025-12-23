using System;
using System.Windows.Forms;
using StudentCourseTracker.Helpers;
using StudentCourseTracker.Models;
using StudentCourseTracker.Services;

namespace StudentCourseTracker.Forms
{
    public partial class FrmCourseAdd : Form
    {
        private readonly FirebaseAuthService _auth;
        private readonly IFirestoreService _service;

        private readonly bool _isEdit;
        private readonly string _editId;

        public Course CreatedCourse { get; private set; }

        public FrmCourseAdd()
        {
            InitializeComponent();
            _auth = new FirebaseAuthService(AppConfig.FirebaseWebApiKey);
            _service = new FirebaseFirestoreService();

            this.Text = "Ders Ekle";
            btnSave.Text = "Kaydet";
        }

        
        private void FrmCourseAdd_Load(object sender, EventArgs e)
        {
           
        }

        
        public FrmCourseAdd(Course courseToEdit) : this()
        {
            if (courseToEdit == null) return;

            _isEdit = true;
            _editId = courseToEdit.Id;

            txtName.Text = courseToEdit.Name;
            txtInstructor.Text = courseToEdit.Instructor;

            int val = courseToEdit.Credit;
            if (val < (int)nudCredit.Minimum) val = (int)nudCredit.Minimum;
            if (val > (int)nudCredit.Maximum) val = (int)nudCredit.Maximum;
            nudCredit.Value = val;

            this.Text = "Ders Güncelle";
            btnSave.Text = "Güncelle";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string instructor = txtInstructor.Text.Trim();
            int credit = (int)nudCredit.Value;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Ders adı boş olamaz.", "Uyarı");
                return;
            }

            if (string.IsNullOrWhiteSpace(instructor))
            {
                MessageBox.Show("Öğretim görevlisi boş olamaz.", "Uyarı");
                return;
            }

            try
            {
                btnSave.Enabled = false;

                string token = await _auth.SignInAnonymouslyAsync();

                var course = new Course
                {
                    Name = name,
                    Instructor = instructor,
                    Credit = credit
                };

                if (_isEdit)
                {
                    course.Id = _editId;
                    await _service.UpdateCourseAsync(token, course);
                }
                else
                {
                    string newId = await _service.AddCourseAsync(token, course);
                    course.Id = newId;
                }

                CreatedCourse = course;

                MessageBox.Show(_isEdit ? "Ders güncellendi." : "Ders başarıyla eklendi.", "Bilgi");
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
    }
}
