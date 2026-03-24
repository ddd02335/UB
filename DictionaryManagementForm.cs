using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace TeacherAccounting
{
    public partial class DictionaryManagementForm : Form
    {
        private NpgsqlDataAdapter adapter;
        private DataTable table;
        private NpgsqlCommandBuilder builder;

        public DictionaryManagementForm()
        {
            InitializeComponent();
            cboDictionary.SelectedIndex = 0;
        }

        private void cboDictionary_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDictionary.SelectedIndex < 0) return;

            string selection = cboDictionary.SelectedItem.ToString();
            string tableName = "";
            string idCol = "id";

            if (selection.Contains("disciplines")) 
            {
                tableName = "disciplines";
                idCol = "discipline_id";
            }
            else if (selection.Contains("departments")) tableName = "departments";
            else if (selection.Contains("faculties")) 
            {
                tableName = "faculties";
                idCol = "faculty_id";
            }
            else if (selection.Contains("positions")) tableName = "positions";

            LoadTable(tableName, idCol);
        }

        private void LoadTable(string tableName, string idCol)
        {
            try
            {
                table = new DataTable();
                var conn = DatabaseHelper.GetConnection();
                adapter = new NpgsqlDataAdapter($"SELECT * FROM {tableName} ORDER BY {idCol}", conn);
                builder = new NpgsqlCommandBuilder(adapter);
                
                adapter.Fill(table);
                dgvDictionary.DataSource = table;

                if (dgvDictionary.Columns[idCol] != null)
                {
                    dgvDictionary.Columns[idCol].HeaderText = "Номер";
                    // Only allow editing Name, not ID
                    dgvDictionary.Columns[idCol].ReadOnly = true; 
                }
                
                if (dgvDictionary.Columns["name"] != null) dgvDictionary.Columns["name"].HeaderText = "Название";
                if (dgvDictionary.Columns["discipline_name"] != null) dgvDictionary.Columns["discipline_name"].HeaderText = "Название";
                if (dgvDictionary.Columns["faculty_id"] != null) dgvDictionary.Columns["faculty_id"].HeaderText = "ID Факультета";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке справочника: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (adapter == null || table == null) return;

            try
            {
                // End edit on current cell to persist changes to the DataTable
                dgvDictionary.EndEdit();
                var changedRows = table.GetChanges();
                if (changedRows != null)
                {
                    adapter.Update(table);
                    table.AcceptChanges();
                    MessageBox.Show("Изменения успешно сохранены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Reload table to ensure DB generated IDs are visible
                    cboDictionary_SelectedIndexChanged(null, null);
                }
                else
                {
                    MessageBox.Show("Нет изменений для сохранения.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Невозможно удалить запись, так как она используется в других таблицах (например, назначена преподавателю).", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadTable(
                    cboDictionary.SelectedItem.ToString().Contains("disciplines") ? "disciplines" :
                    cboDictionary.SelectedItem.ToString().Contains("departments") ? "departments" :
                    cboDictionary.SelectedItem.ToString().Contains("faculties") ? "faculties" : "positions",
                    cboDictionary.SelectedItem.ToString().Contains("disciplines") ? "discipline_id" : 
                    cboDictionary.SelectedItem.ToString().Contains("faculties") ? "faculty_id" : "id"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
