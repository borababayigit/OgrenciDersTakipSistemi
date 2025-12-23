using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentCourseTracker.Helpers;
using StudentCourseTracker.Services;
using StudentCourseTracker.Forms;


namespace StudentCourseTracker.Forms
{
    public partial class FrmCourses : Form
    {
        private readonly FirebaseAuthService _auth;
        private readonly IFirestoreService _service;

        public FrmCourses()
        {
            InitializeComponent();

            _auth = new FirebaseAuthService(AppConfig.FirebaseWebApiKey);
            _service = new FirebaseFirestoreService();

            GridGorunumunuDuzelt();

            
            dgvCourses.CellDoubleClick += dgvCourses_CellDoubleClick;
        }

        private void GridGorunumunuDuzelt()
        {
            dgvCourses.EnableHeadersVisualStyles = false;

            dgvCourses.BackgroundColor = Color.White;
            dgvCourses.DefaultCellStyle.BackColor = Color.White;
            dgvCourses.DefaultCellStyle.ForeColor = SystemColors.ControlText;

            dgvCourses.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.ControlLight;
            dgvCourses.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;

            dgvCourses.GridColor = SystemColors.ControlDark;
            dgvCourses.RowHeadersVisible = false;
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.ReadOnly = true;
            dgvCourses.AllowUserToAddRows = false;

            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        }

        private async void FrmCourses_Load(object sender, EventArgs e)
        {
            SutunlariHazirla();
            await DersleriYukleAsync();
        }

        private void SutunlariHazirla()
        {
            dgvCourses.AutoGenerateColumns = false;
            dgvCourses.Columns.Clear();

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Ders Adı",
                Name = "colName"
            });

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Instructor",
                HeaderText = "Öğretim Görevlisi",
                Name = "colInstructor"
            });

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Credit",
                HeaderText = "Kredi",
                Name = "colCredit"
            });
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await DersleriYukleAsync();
        }

        private async Task DersleriYukleAsync()
        {
            try
            {
                btnRefresh.Enabled = false;

                string token = await _auth.SignInAnonymouslyAsync();
                var dersler = await _service.GetCoursesAsync(token);

                dgvCourses.DataSource = null;
                dgvCourses.DataSource = dersler;
                dgvCourses.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dersler yüklenemedi:\n" + ex.Message, "Hata");
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

        private async void btnAddCourse_Click(object sender, EventArgs e)
        {
            using (var f = new FrmCourseAdd())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    await DersleriYukleAsync();
                }
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCourses.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek için bir ders seçin.", "Uyarı");
                return;
            }

            var selected = dgvCourses.CurrentRow.DataBoundItem as StudentCourseTracker.Models.Course;
            if (selected == null)
            {
                MessageBox.Show("Seçili ders okunamadı.", "Hata");
                return;
            }

            var confirm = MessageBox.Show(
                $"Seçili dersi silmek istiyor musunuz?\n\n{selected.Name}",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                btnDelete.Enabled = false;

                string token = await _auth.SignInAnonymouslyAsync();
                await _service.DeleteCourseAsync(token, selected.Id);

                await DersleriYukleAsync();
                MessageBox.Show("Ders silindi.", "Bilgi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ders silinemedi:\n" + ex.Message, "Hata");
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            await SeciliDersiDuzenleAsync();
        }

        private async void dgvCourses_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            await SeciliDersiDuzenleAsync();
        }

        private async Task SeciliDersiDuzenleAsync()
        {
            if (dgvCourses.CurrentRow == null)
            {
                MessageBox.Show("Lütfen düzenlemek için bir ders seçin.", "Uyarı");
                return;
            }

            var selected = dgvCourses.CurrentRow.DataBoundItem as StudentCourseTracker.Models.Course;
            if (selected == null)
            {
                MessageBox.Show("Seçili ders okunamadı.", "Hata");
                return;
            }

            using (var f = new FrmCourseAdd(selected))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    await DersleriYukleAsync();
                }
            }
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            new FrmStudents().ShowDialog();
        }

        private void btnAssignments_Click(object sender, EventArgs e)
        {
            new FrmAssignments().ShowDialog();

        }
    }
}

