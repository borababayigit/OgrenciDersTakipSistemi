namespace StudentCourseTracker
{
    partial class Form1
    {
        
        private System.ComponentModel.IContainer components = null;

        
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        
        private void InitializeComponent()
        {
            this.button3 = new System.Windows.Forms.Button();
            this.btnOpenCourses = new System.Windows.Forms.Button();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(525, 61);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(158, 23);
            this.button3.TabIndex = 0;
            this.button3.Text = "Dersleri Test Et";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.btnTestCourses_Click);
            // 
            // btnOpenCourses
            // 
            this.btnOpenCourses.Location = new System.Drawing.Point(261, 61);
            this.btnOpenCourses.Name = "btnOpenCourses";
            this.btnOpenCourses.Size = new System.Drawing.Size(158, 23);
            this.btnOpenCourses.TabIndex = 1;
            this.btnOpenCourses.Text = "Dersleri Listele";
            this.btnOpenCourses.UseVisualStyleBackColor = true;
            this.btnOpenCourses.Click += new System.EventHandler(this.btnOpenCourses_Click);
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.button3);
            this.pnlTop.Controls.Add(this.btnOpenCourses);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1024, 103);
            this.pnlTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(381, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 17);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Öğrenci Ders Takip Sistemi";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1024, 527);
            this.Controls.Add(this.pnlTop);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnTestCourses;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnOpenCourses;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
    }
}

