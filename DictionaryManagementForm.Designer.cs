namespace TeacherAccounting
{
    partial class DictionaryManagementForm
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
            this.cboDictionary = new System.Windows.Forms.ComboBox();
            this.lblDictionary = new System.Windows.Forms.Label();
            this.dgvDictionary = new System.Windows.Forms.DataGridView();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDictionary)).BeginInit();
            this.SuspendLayout();
            
            this.cboDictionary.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDictionary.FormattingEnabled = true;
            this.cboDictionary.Items.AddRange(new object[] {
            "Дисциплины (disciplines)",
            "Кафедры (departments)",
            "Факультеты (faculties)",
            "Должности (positions)"});
            this.cboDictionary.Location = new System.Drawing.Point(110, 15);
            this.cboDictionary.Name = "cboDictionary";
            this.cboDictionary.Size = new System.Drawing.Size(460, 21);
            this.cboDictionary.TabIndex = 0;
            this.cboDictionary.SelectedIndexChanged += new System.EventHandler(this.cboDictionary_SelectedIndexChanged);
            
            this.lblDictionary.AutoSize = true;
            this.lblDictionary.Location = new System.Drawing.Point(12, 18);
            this.lblDictionary.Name = "lblDictionary";
            this.lblDictionary.Size = new System.Drawing.Size(73, 13);
            this.lblDictionary.TabIndex = 1;
            this.lblDictionary.Text = "Справочник:";
            
            this.dgvDictionary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDictionary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDictionary.Location = new System.Drawing.Point(12, 50);
            this.dgvDictionary.Name = "dgvDictionary";
            this.dgvDictionary.Size = new System.Drawing.Size(560, 350);
            this.dgvDictionary.TabIndex = 2;
            
            this.btnSave.Location = new System.Drawing.Point(422, 410);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 30);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Сохранить изменения";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 461);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dgvDictionary);
            this.Controls.Add(this.lblDictionary);
            this.Controls.Add(this.cboDictionary);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DictionaryManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Управление справочниками";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDictionary)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox cboDictionary;
        private System.Windows.Forms.Label lblDictionary;
        private System.Windows.Forms.DataGridView dgvDictionary;
        private System.Windows.Forms.Button btnSave;
    }
}
