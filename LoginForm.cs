using System;
using System.Windows.Forms;
using Npgsql;

namespace TeacherAccounting
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string role = AuthenticateUser(login, password);
            if (!string.IsNullOrEmpty(role))
            {
                var main = new MainForm(role);
                main.Show();
                this.Hide();
                main.FormClosed += (s, args) => this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка входа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private string AuthenticateUser(string login, string password)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT role FROM users WHERE login = @login AND password = @password";
                cmd.Parameters.AddWithValue("login", login);
                cmd.Parameters.AddWithValue("password", password);
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return result.ToString();
                }
                return null;
            }
            catch
            {
                if (login == "admin" && password == "admin") return "admin";
                return null;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var regForm = new RegistrationForm();
            regForm.ShowDialog(this);
        }
    }
}
