using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Npgsql;

namespace TeacherAccounting
{
    public partial class TeachingLoadForm : Form
    {
        public TeachingLoadForm()
        {
            InitializeComponent();
            LoadTeachers();
            LoadDisciplines();
            LoadFilterData();
            LoadData();
            cboSemester.SelectedIndex = 0;
        }

        private void LoadFilterData()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                // Teachers
                var filterTeachers = new List<ComboBoxItem>();
                filterTeachers.Add(new ComboBoxItem { Id = 0, Name = "Все" });
                using var cmdT = new NpgsqlCommand("SELECT id, full_name FROM teachers ORDER BY full_name", conn);
                using var readerT = cmdT.ExecuteReader();
                while (readerT.Read()) 
                {
                    filterTeachers.Add(new ComboBoxItem 
                    { 
                        Id = readerT.IsDBNull(0) ? 0 : Convert.ToInt32(readerT.GetValue(0)), 
                        Name = readerT.IsDBNull(1) ? "" : readerT.GetValue(1).ToString() 
                    });
                }
                readerT.Close();
                cboFilterTeacher.DataSource = filterTeachers;
                cboFilterTeacher.DisplayMember = "Name";
                cboFilterTeacher.ValueMember = "Id";

                // Year (String)
                cboFilterYear.Items.Clear();
                cboFilterYear.Items.Add("Все");
                using var cmdY = new NpgsqlCommand("SELECT DISTINCT academic_year FROM teaching_load ORDER BY academic_year", conn);
                using var readerY = cmdY.ExecuteReader();
                while (readerY.Read()) 
                {
                    if (!readerY.IsDBNull(0)) cboFilterYear.Items.Add(readerY.GetValue(0).ToString());
                }
                readerY.Close();
                
                // Disciplines
                var filterDisciplines = new List<ComboBoxItem>();
                filterDisciplines.Add(new ComboBoxItem { Id = 0, Name = "Все" });
                using var cmdD = new NpgsqlCommand("SELECT discipline_id, discipline_name FROM disciplines ORDER BY discipline_name", conn);
                using var readerD = cmdD.ExecuteReader();
                while (readerD.Read()) 
                {
                    filterDisciplines.Add(new ComboBoxItem 
                    { 
                        Id = readerD.IsDBNull(0) ? 0 : Convert.ToInt32(readerD.GetValue(0)), 
                        Name = readerD.IsDBNull(1) ? "" : readerD.GetValue(1).ToString() 
                    });
                }
                readerD.Close();
                cboFilterDiscipline.DataSource = filterDisciplines;
                cboFilterDiscipline.DisplayMember = "Name";
                cboFilterDiscipline.ValueMember = "Id";

                // Departments
                var filterDepartments = new List<ComboBoxItem>();
                filterDepartments.Add(new ComboBoxItem { Id = 0, Name = "Все" });
                using var cmdDept = new NpgsqlCommand("SELECT id, name FROM departments ORDER BY name", conn);
                using var readerDept = cmdDept.ExecuteReader();
                while (readerDept.Read()) 
                {
                    filterDepartments.Add(new ComboBoxItem 
                    { 
                        Id = readerDept.IsDBNull(0) ? 0 : Convert.ToInt32(readerDept.GetValue(0)), 
                        Name = readerDept.IsDBNull(1) ? "" : readerDept.GetValue(1).ToString() 
                    });
                }
                readerDept.Close();
                cboFilterDepartment.DataSource = filterDepartments;
                cboFilterDepartment.DisplayMember = "Name";
                cboFilterDepartment.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных для фильтров: " + ex.Message);
            }

            cboFilterYear.SelectedIndex = 0;
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            if (cboFilterTeacher.Items.Count == 0 && cboFilterTeacher.DataSource == null) return;

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                var sql = new StringBuilder(
                    "SELECT tl.load_id, t.full_name, tl.academic_year, d.discipline_name, dept.name AS department_name, tl.hours_count, tl.semester_type " +
                    "FROM teaching_load tl " +
                    "JOIN teachers t ON tl.teacher_id = t.id " +
                    "JOIN disciplines d ON tl.discipline_id = d.discipline_id " +
                    "LEFT JOIN departments dept ON t.department_id = dept.id " +
                    "WHERE 1=1 ");

                if (cboFilterTeacher.SelectedIndex > 0 && cboFilterTeacher.SelectedValue is int tId && tId > 0)
                    sql.Append(" AND tl.teacher_id = @teacherId");
                if (cboFilterYear.SelectedIndex > 0)
                    sql.Append(" AND tl.academic_year = @year");
                if (cboFilterDiscipline.SelectedIndex > 0 && cboFilterDiscipline.SelectedValue is int dId && dId > 0)
                    sql.Append(" AND tl.discipline_id = @discId");
                if (cboFilterDepartment.SelectedIndex > 0 && cboFilterDepartment.SelectedValue is int deptId && deptId > 0)
                    sql.Append(" AND t.department_id = @deptId");

                sql.Append(" ORDER BY d.discipline_name, tl.hours_count DESC, t.full_name");

                using var cmd = new NpgsqlCommand(sql.ToString(), conn);
                if (cboFilterTeacher.SelectedIndex > 0 && cboFilterTeacher.SelectedValue is int tIdVal && tIdVal > 0) 
                    cmd.Parameters.AddWithValue("teacherId", tIdVal);
                if (cboFilterYear.SelectedIndex > 0) 
                    cmd.Parameters.AddWithValue("year", cboFilterYear.SelectedItem.ToString());
                if (cboFilterDiscipline.SelectedIndex > 0 && cboFilterDiscipline.SelectedValue is int dIdVal && dIdVal > 0) 
                    cmd.Parameters.AddWithValue("discId", dIdVal);
                if (cboFilterDepartment.SelectedIndex > 0 && cboFilterDepartment.SelectedValue is int deptIdVal && deptIdVal > 0) 
                    cmd.Parameters.AddWithValue("deptId", deptIdVal);

                using var reader = cmd.ExecuteReader();
                var dt = new DataTable();
                dt.Load(reader);
                dgvLoads.DataSource = dt;

                if (dgvLoads.Columns["load_id"] != null)
                {
                    dgvLoads.Columns["load_id"].Visible = true;
                    dgvLoads.Columns["load_id"].HeaderText = "Номер";
                }
                if (dgvLoads.Columns["full_name"] != null) dgvLoads.Columns["full_name"].HeaderText = "ФИО";
                if (dgvLoads.Columns["academic_year"] != null) dgvLoads.Columns["academic_year"].HeaderText = "Год";
                if (dgvLoads.Columns["discipline_name"] != null) dgvLoads.Columns["discipline_name"].HeaderText = "Дисциплина";
                if (dgvLoads.Columns["department_name"] != null) dgvLoads.Columns["department_name"].HeaderText = "Кафедра";
                if (dgvLoads.Columns["hours_count"] != null) dgvLoads.Columns["hours_count"].HeaderText = "Часы";
                if (dgvLoads.Columns["semester_type"] != null) dgvLoads.Columns["semester_type"].HeaderText = "Семестр";

                if (dt.Rows.Count == 0)
                {
                    this.Text = "Учебная нагрузка — Записей не найдено";
                }
                else
                {
                    this.Text = $"Учебная нагрузка (Найдено записей: {dt.Rows.Count})";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void LoadTeachers()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string sql = "SELECT id, full_name FROM teachers ORDER BY full_name";
                using var cmd = new NpgsqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                
                var teachers = new List<ComboBoxItem>();
                while (reader.Read())
                {
                    teachers.Add(new ComboBoxItem 
                    { 
                        Id = reader.IsDBNull(0) ? 0 : Convert.ToInt32(reader.GetValue(0)), 
                        Name = reader.IsDBNull(1) ? "" : reader.GetValue(1).ToString()
                    });
                }
                
                cboTeacher.DataSource = teachers;
                cboTeacher.DisplayMember = "Name";
                cboTeacher.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки преподавателей: " + ex.Message);
            }
        }

        private void LoadDisciplines()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string sql = "SELECT discipline_id, discipline_name FROM disciplines ORDER BY discipline_name";
                using var cmd = new NpgsqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                
                var disciplines = new List<ComboBoxItem>();
                while (reader.Read())
                {
                    disciplines.Add(new ComboBoxItem 
                    { 
                        Id = reader.IsDBNull(0) ? 0 : Convert.ToInt32(reader.GetValue(0)), 
                        Name = reader.IsDBNull(1) ? "" : reader.GetValue(1).ToString()
                    });
                }
                
                cboDiscipline.DataSource = disciplines;
                cboDiscipline.DisplayMember = "Name";
                cboDiscipline.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки дисциплин: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboTeacher.SelectedValue == null || cboDiscipline.SelectedValue == null)
            {
                MessageBox.Show("Пожалуйста, выберите преподавателя и дисциплину.");
                return;
            }

            if (numHours.Value <= 0)
            {
                MessageBox.Show("Количество часов должно быть больше нуля.");
                return;
            }

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string sql = "INSERT INTO teaching_load (teacher_id, discipline_id, academic_year, hours_count, semester_type) " +
                           "VALUES (@teacherId, @disciplineId, @year, @hours, @semester)";
                
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("teacherId", (int)cboTeacher.SelectedValue);
                cmd.Parameters.AddWithValue("disciplineId", (int)cboDiscipline.SelectedValue);
                cmd.Parameters.AddWithValue("year", numNewYear.Value.ToString());
                cmd.Parameters.AddWithValue("hours", (int)numHours.Value);
                cmd.Parameters.AddWithValue("semester", cboSemester.SelectedItem?.ToString() ?? "");
                
                cmd.ExecuteNonQuery();
                MessageBox.Show("Нагрузка успешно сохранена.");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvLoads.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите запись для удаления.");
                return;
            }

            var confirmResult = MessageBox.Show("Вы уверены, что хотите удалить выбранную нагрузку?",
                                     "Подтверждение удаления",
                                     MessageBoxButtons.YesNo);
            if (confirmResult != DialogResult.Yes) return;

            try
            {
                int loadId = Convert.ToInt32(dgvLoads.SelectedRows[0].Cells["load_id"].Value);
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string sql = "DELETE FROM teaching_load WHERE load_id = @id";
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("id", loadId);
                cmd.ExecuteNonQuery();
                
                MessageBox.Show("Запись удалена.");
                LoadData();
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Невозможно удалить запись из-за связи с другими таблицами.", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvLoads.DataSource is not DataTable table || table.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Экспорт",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new SaveFileDialog();
            dlg.Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt";
            dlg.FileName = "Учебная_Нагрузка";
            dlg.DefaultExt = "csv";

            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                using var writer = new StreamWriter(dlg.FileName, false, Encoding.UTF8);
                writer.WriteLine("Номер;ФИО;Год;Дисциплина;Кафедра;Часы;Семестр");

                foreach (DataRow row in table.Rows)
                {
                    string id = row["load_id"]?.ToString() ?? string.Empty;
                    string fio = row["full_name"]?.ToString() ?? string.Empty;
                    string year = row["academic_year"]?.ToString() ?? string.Empty;
                    string disc = row["discipline_name"]?.ToString() ?? string.Empty;
                    string dept = row["department_name"]?.ToString() ?? string.Empty;
                    string hours = row["hours_count"]?.ToString() ?? string.Empty;
                    string sem = row["semester_type"]?.ToString() ?? string.Empty;

                    writer.WriteLine($"{Escape(id)};{Escape(fio)};{Escape(year)};{Escape(disc)};{Escape(dept)};{Escape(hours)};{Escape(sem)}");
                }

                MessageBox.Show($"Файл сохранён:\n{dlg.FileName}", "Экспорт выполнен",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при экспорте: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string Escape(string value)
        {
            if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }

        private class ComboBoxItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
    }
}
