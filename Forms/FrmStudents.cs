using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentCourseTracker.Helpers;
using StudentCourseTracker.Services;

namespace StudentCourseTracker.Forms
{
    public partial class FrmStudents : Form
    {
        private readonly FirebaseAuthService _auth;
        private readonly IFirestoreService _service;

        public FrmStudents()
        {
            InitializeComponent();

            _auth = new FirebaseAuthService(AppConfig.FirebaseWebApiKey);
            _service = new FirebaseFirestoreService();

            GridAyarla();
            dgvStudents.CellDoubleClick += dgvStudents_CellDoubleClick;
        }

        private void GridAyarla()
        {
            dgvStudents.EnableHeadersVisualStyles = false;

            dgvStudents.BackgroundColor = Color.White;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;

            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dgvStudents.AutoGenerateColumns = false;
            dgvStudents.Columns.Clear();

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FullName",
                HeaderText = "Ad Soyad",
                Name = "colFullName"
            });

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StudentNo",
                HeaderText = "Öğrenci No",
                Name = "colStudentNo"
            });
        }

        private async void FrmStudents_Load(object sender, EventArgs e)
        {
            await OgrencileriYukleAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await OgrencileriYukleAsync();
        }

        private async Task OgrencileriYukleAsync()
        {
            try
            {
                btnRefresh.Enabled = false;

                string token = await _auth.SignInAnonymouslyAsync();
                var list = await _service.GetStudentsAsync(token);

                dgvStudents.DataSource = null;
                dgvStudents.DataSource = list;
                dgvStudents.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğrenciler yüklenemedi:\n" + ex.Message, "Hata");
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            using (var f = new FrmStudentAdd())
            {
                if (f.ShowDialog() == DialogResult.OK)
                    await OgrencileriYukleAsync();
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            await SeciliOgrenciyiDuzenleAsync();
        }

        private async void dgvStudents_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            await SeciliOgrenciyiDuzenleAsync();
        }

        private async Task SeciliOgrenciyiDuzenleAsync()
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("Lütfen düzenlemek için bir öğrenci seçin.", "Uyarı");
                return;
            }

            var selected = dgvStudents.CurrentRow.DataBoundItem as StudentCourseTracker.Models.Student;
            if (selected == null)
            {
                MessageBox.Show("Seçili öğrenci okunamadı.", "Hata");
                return;
            }

            using (var f = new FrmStudentAdd(selected))
            {
                if (f.ShowDialog() == DialogResult.OK)
                    await OgrencileriYukleAsync();
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek için bir öğrenci seçin.", "Uyarı");
                return;
            }

            var selected = dgvStudents.CurrentRow.DataBoundItem as StudentCourseTracker.Models.Student;
            if (selected == null)
            {
                MessageBox.Show("Seçili öğrenci okunamadı.", "Hata");
                return;
            }

            var confirm = MessageBox.Show(
                $"Seçili öğrenciyi silmek istiyor musunuz?\n\n{selected.FullName} ({selected.StudentNo})",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                btnDelete.Enabled = false;

                string token = await _auth.SignInAnonymouslyAsync();
                await _service.DeleteStudentAsync(token, selected.Id);

                await OgrencileriYukleAsync();
                MessageBox.Show("Öğrenci silindi.", "Bilgi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğrenci silinemedi:\n" + ex.Message, "Hata");
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }
    }
}
