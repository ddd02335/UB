namespace TeacherAccounting
{
    partial class TeachingLoadForm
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

        private void InitializeComponent()
        {
            this.dgvLoads = new System.Windows.Forms.DataGridView();
            this.btnDelete = new System.Windows.Forms.Button();
            this.grpNewLoad = new System.Windows.Forms.GroupBox();
            this.lblTeacher = new System.Windows.Forms.Label();
            this.cboTeacher = new System.Windows.Forms.ComboBox();
            this.lblDiscipline = new System.Windows.Forms.Label();
            this.cboDiscipline = new System.Windows.Forms.ComboBox();
            this.lblHours = new System.Windows.Forms.Label();
            this.numHours = new System.Windows.Forms.NumericUpDown();
            this.lblSemester = new System.Windows.Forms.Label();
            this.cboSemester = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.lblFilterTeacher = new System.Windows.Forms.Label();
            this.cboFilterTeacher = new System.Windows.Forms.ComboBox();
            this.lblFilterYear = new System.Windows.Forms.Label();
            this.cboFilterYear = new System.Windows.Forms.ComboBox();
            this.lblFilterDiscipline = new System.Windows.Forms.Label();
            this.cboFilterDiscipline = new System.Windows.Forms.ComboBox();
            this.lblFilterDepartment = new System.Windows.Forms.Label();
            this.cboFilterDepartment = new System.Windows.Forms.ComboBox();
            this.btnExport = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvLoads)).BeginInit();
            this.grpNewLoad.SuspendLayout();
            this.grpFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHours)).BeginInit();
            this.SuspendLayout();

            this.dgvLoads.AllowUserToAddRows = false;
            this.dgvLoads.AllowUserToDeleteRows = false;
            this.dgvLoads.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoads.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoads.Location = new System.Drawing.Point(12, 90);
            this.dgvLoads.MultiSelect = false;
            this.dgvLoads.Name = "dgvLoads";
            this.dgvLoads.ReadOnly = true;
            this.dgvLoads.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoads.Size = new System.Drawing.Size(760, 222);
            this.dgvLoads.TabIndex = 0;

            this.btnDelete.Location = new System.Drawing.Point(672, 318);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 30);
            this.btnDelete.TabIndex = 1;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.grpFilter.Controls.Add(this.lblFilterTeacher);
            this.grpFilter.Controls.Add(this.cboFilterTeacher);
            this.grpFilter.Controls.Add(this.lblFilterYear);
            this.grpFilter.Controls.Add(this.cboFilterYear);
            this.grpFilter.Controls.Add(this.lblFilterDiscipline);
            this.grpFilter.Controls.Add(this.cboFilterDiscipline);
            this.grpFilter.Controls.Add(this.lblFilterDepartment);
            this.grpFilter.Controls.Add(this.cboFilterDepartment);
            this.grpFilter.Controls.Add(this.btnExport);
            this.grpFilter.Location = new System.Drawing.Point(12, 12);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(760, 70);
            this.grpFilter.TabIndex = 10;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Фильтры";

            this.lblFilterTeacher.AutoSize = true;
            this.lblFilterTeacher.Location = new System.Drawing.Point(10, 20);
            this.lblFilterTeacher.Name = "lblFilterTeacher";
            this.lblFilterTeacher.Size = new System.Drawing.Size(89, 13);
            this.lblFilterTeacher.Text = "Преподаватель:";

            this.cboFilterTeacher.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterTeacher.Location = new System.Drawing.Point(10, 40);
            this.cboFilterTeacher.Name = "cboFilterTeacher";
            this.cboFilterTeacher.Size = new System.Drawing.Size(180, 21);
            this.cboFilterTeacher.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);

            this.lblFilterYear.AutoSize = true;
            this.lblFilterYear.Location = new System.Drawing.Point(200, 20);
            this.lblFilterYear.Name = "lblFilterYear";
            this.lblFilterYear.Size = new System.Drawing.Size(75, 13);
            this.lblFilterYear.Text = "Учебный год:";

            this.cboFilterYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterYear.Location = new System.Drawing.Point(200, 40);
            this.cboFilterYear.Name = "cboFilterYear";
            this.cboFilterYear.Size = new System.Drawing.Size(100, 21);
            this.cboFilterYear.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);

            this.lblFilterDiscipline.AutoSize = true;
            this.lblFilterDiscipline.Location = new System.Drawing.Point(310, 20);
            this.lblFilterDiscipline.Name = "lblFilterDiscipline";
            this.lblFilterDiscipline.Size = new System.Drawing.Size(73, 13);
            this.lblFilterDiscipline.Text = "Дисциплина:";

            this.cboFilterDiscipline.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterDiscipline.Location = new System.Drawing.Point(310, 40);
            this.cboFilterDiscipline.Name = "cboFilterDiscipline";
            this.cboFilterDiscipline.Size = new System.Drawing.Size(160, 21);
            this.cboFilterDiscipline.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);

            this.lblFilterDepartment.AutoSize = true;
            this.lblFilterDepartment.Location = new System.Drawing.Point(480, 20);
            this.lblFilterDepartment.Name = "lblFilterDepartment";
            this.lblFilterDepartment.Size = new System.Drawing.Size(55, 13);
            this.lblFilterDepartment.Text = "Кафедра:";

            this.cboFilterDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterDepartment.Location = new System.Drawing.Point(480, 40);
            this.cboFilterDepartment.Name = "cboFilterDepartment";
            this.cboFilterDepartment.Size = new System.Drawing.Size(150, 21);
            this.cboFilterDepartment.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);

            this.btnExport.Location = new System.Drawing.Point(640, 38);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(110, 23);
            this.btnExport.Text = "Экспорт отчёта";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            this.grpNewLoad.Controls.Add(this.lblTeacher);
            this.grpNewLoad.Controls.Add(this.cboTeacher);
            this.grpNewLoad.Controls.Add(this.lblDiscipline);
            this.grpNewLoad.Controls.Add(this.cboDiscipline);
            this.grpNewLoad.Controls.Add(this.lblHours);
            this.grpNewLoad.Controls.Add(this.numHours);
            this.grpNewLoad.Controls.Add(this.lblSemester);
            this.grpNewLoad.Controls.Add(this.cboSemester);
            this.grpNewLoad.Controls.Add(this.btnSave);
            this.lblNewYear = new System.Windows.Forms.Label();
            this.numNewYear = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numNewYear)).BeginInit();
            
            this.grpNewLoad.Controls.Add(this.lblNewYear);
            this.grpNewLoad.Controls.Add(this.numNewYear);
            this.grpNewLoad.Location = new System.Drawing.Point(12, 350);
            this.grpNewLoad.Name = "grpNewLoad";
            this.grpNewLoad.Size = new System.Drawing.Size(760, 150);
            this.grpNewLoad.TabIndex = 2;
            this.grpNewLoad.TabStop = false;
            this.grpNewLoad.Text = "Назначить новую нагрузку";

            this.lblTeacher.AutoSize = true;
            this.lblTeacher.Location = new System.Drawing.Point(20, 25);
            this.lblTeacher.Name = "lblTeacher";
            this.lblTeacher.Size = new System.Drawing.Size(89, 13);
            this.lblTeacher.TabIndex = 0;
            this.lblTeacher.Text = "Преподаватель:";

            this.cboTeacher.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTeacher.FormattingEnabled = true;
            this.cboTeacher.Location = new System.Drawing.Point(23, 41);
            this.cboTeacher.Name = "cboTeacher";
            this.cboTeacher.Size = new System.Drawing.Size(300, 21);
            this.cboTeacher.TabIndex = 1;

            this.lblDiscipline.AutoSize = true;
            this.lblDiscipline.Location = new System.Drawing.Point(20, 75);
            this.lblDiscipline.Name = "lblDiscipline";
            this.lblDiscipline.Size = new System.Drawing.Size(73, 13);
            this.lblDiscipline.TabIndex = 2;
            this.lblDiscipline.Text = "Дисциплина:";

            this.cboDiscipline.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDiscipline.FormattingEnabled = true;
            this.cboDiscipline.Location = new System.Drawing.Point(23, 91);
            this.cboDiscipline.Name = "cboDiscipline";
            this.cboDiscipline.Size = new System.Drawing.Size(300, 21);
            this.cboDiscipline.TabIndex = 3;

            this.lblHours.AutoSize = true;
            this.lblHours.Location = new System.Drawing.Point(350, 25);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new System.Drawing.Size(100, 13);
            this.lblHours.TabIndex = 4;
            this.lblHours.Text = "Количество часов:";

            this.numHours.Location = new System.Drawing.Point(353, 41);
            this.numHours.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numHours.Name = "numHours";
            this.numHours.Size = new System.Drawing.Size(100, 20);
            this.numHours.TabIndex = 5;

            this.lblSemester.AutoSize = true;
            this.lblSemester.Location = new System.Drawing.Point(470, 25);
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Size = new System.Drawing.Size(54, 13);
            this.lblSemester.TabIndex = 6;
            this.lblSemester.Text = "Семестр:";

            this.cboSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSemester.FormattingEnabled = true;
            this.cboSemester.Items.AddRange(new object[] { "Осенний", "Весенний" });
            this.cboSemester.Location = new System.Drawing.Point(473, 41);
            this.cboSemester.Name = "cboSemester";
            this.cboSemester.Size = new System.Drawing.Size(180, 21);
            this.cboSemester.TabIndex = 7;

            this.btnSave.Location = new System.Drawing.Point(23, 118);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(300, 23);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.lblNewYear.AutoSize = true;
            this.lblNewYear.Location = new System.Drawing.Point(350, 75);
            this.lblNewYear.Name = "lblNewYear";
            this.lblNewYear.Size = new System.Drawing.Size(75, 13);
            this.lblNewYear.Text = "Учебный год:";

            this.numNewYear.Location = new System.Drawing.Point(353, 91);
            this.numNewYear.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            this.numNewYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.numNewYear.Value = new decimal(new int[] { 2024, 0, 0, 0 });
            this.numNewYear.Name = "numNewYear";
            this.numNewYear.Size = new System.Drawing.Size(100, 20);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 511);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.grpNewLoad);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgvLoads);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TeachingLoadForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Учебная нагрузка";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoads)).EndInit();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.grpNewLoad.ResumeLayout(false);
            this.grpNewLoad.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNewYear)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvLoads;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.GroupBox grpNewLoad;
        private System.Windows.Forms.Label lblTeacher;
        private System.Windows.Forms.ComboBox cboTeacher;
        private System.Windows.Forms.Label lblDiscipline;
        private System.Windows.Forms.ComboBox cboDiscipline;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.NumericUpDown numHours;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.ComboBox cboSemester;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblNewYear;
        private System.Windows.Forms.NumericUpDown numNewYear;

        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.Label lblFilterTeacher;
        private System.Windows.Forms.ComboBox cboFilterTeacher;
        private System.Windows.Forms.Label lblFilterYear;
        private System.Windows.Forms.ComboBox cboFilterYear;
        private System.Windows.Forms.Label lblFilterDiscipline;
        private System.Windows.Forms.ComboBox cboFilterDiscipline;
        private System.Windows.Forms.Label lblFilterDepartment;
        private System.Windows.Forms.ComboBox cboFilterDepartment;
        private System.Windows.Forms.Button btnExport;
    }
}
