using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace TeacherAccounting
{
    public partial class UserManagementForm : Form
    {
        private NpgsqlDataAdapter adapter;
        private DataTable table;
        private NpgsqlCommandBuilder builder;

        private MainForm parentMainForm;

        public UserManagementForm(MainForm parentMainForm)
        {
            InitializeComponent();
            this.parentMainForm = parentMainForm;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                table = new DataTable();
                var conn = DatabaseHelper.GetConnection();
                adapter = new NpgsqlDataAdapter("SELECT id, login, password, role, teacher_id FROM users", conn);
                builder = new NpgsqlCommandBuilder(adapter);
                
                adapter.Fill(table);
                dgvUsers.DataSource = table;

                if (dgvUsers.Columns["password"] != null)
                {
                    if (parentMainForm != null && (parentMainForm.currentUserRole == "Admin" || parentMainForm.currentUserRole == "Админ"))
                    {
                        dgvUsers.Columns["password"].Visible = true;
                    }
                    else
                    {
                        dgvUsers.Columns["password"].Visible = false;
                    }
                }

                if (dgvUsers.Columns["id"] != null)
                {
                    dgvUsers.Columns["id"].HeaderText = "Номер";
                    dgvUsers.Columns["id"].ReadOnly = true; 
                }
                if (dgvUsers.Columns["teacher_id"] != null) dgvUsers.Columns["teacher_id"].HeaderText = "Номер преп.";
                if (dgvUsers.Columns["login"] != null) dgvUsers.Columns["login"].HeaderText = "Логин";
                if (dgvUsers.Columns["password"] != null)
                {
                    dgvUsers.Columns["password"].HeaderText = "Пароль";
                }
                
                if (dgvUsers.Columns["role"] != null && !(dgvUsers.Columns["role"] is DataGridViewComboBoxColumn))
                {
                    int roleIndex = dgvUsers.Columns["role"].Index;
                    dgvUsers.Columns.Remove("role");
                    var roleCol = new DataGridViewComboBoxColumn();
                    roleCol.Name = "role";
                    roleCol.HeaderText = "Роль";
                    roleCol.DataPropertyName = "role";
                    roleCol.Items.AddRange("Админ", "Оператор");
                    dgvUsers.Columns.Insert(roleIndex, roleCol);
                }
                else if (dgvUsers.Columns["role"] != null)
                {
                    dgvUsers.Columns["role"].HeaderText = "Роль";
                }

                if (parentMainForm != null && (string.Equals(parentMainForm.currentUserRole, "Operator", StringComparison.OrdinalIgnoreCase) || parentMainForm.currentUserRole.ToLower().Contains("operator")))
                {
                    dgvUsers.AllowUserToAddRows = false;
                    dgvUsers.AllowUserToDeleteRows = false;
                    dgvUsers.ReadOnly = true;
                    btnSave.Enabled = false;
                    if (this.Controls.ContainsKey("btnDelete")) 
                    {
                        this.Controls["btnDelete"].Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке пользователей: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (adapter == null || table == null) return;

            try
            {
                dgvUsers.EndEdit();
                var changedRows = table.GetChanges();
                if (changedRows != null)
                {
                    adapter.Update(table);
                    table.AcceptChanges();
                    MessageBox.Show("Изменения успешно сохранены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Нет изменений для сохранения.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Пользователь с таким логином уже существует.", "Ошибка уникальности", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null || dgvUsers.CurrentRow.IsNewRow) return;
            if (dgvUsers.CurrentRow.Cells["id"].Value == DBNull.Value) return;

            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["id"].Value);

            var result = MessageBox.Show(
                "Удалить выбранного пользователя?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM users WHERE id = @id";
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvUsers.Columns[e.ColumnIndex].Name == "password" && e.Value != null && !string.IsNullOrEmpty(e.Value.ToString()))
            {
                e.Value = new string('*', e.Value.ToString().Length);
                e.FormattingApplied = true;
            }
        }

        private void dgvUsers_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvUsers.CurrentCell.OwningColumn.Name == "password")
            {
                if (e.Control is TextBox tb)
                {
                    tb.UseSystemPasswordChar = true;
                }
            }
            else
            {
                if (e.Control is TextBox tb)
                {
                    tb.UseSystemPasswordChar = false;
                }
            }
        }
    }
}
