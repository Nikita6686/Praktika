using System;
using System.Windows.Forms;
using System.Data.OleDb;

namespace AttendanceSystem
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
            // Убираем эту строку, так как событие уже подключено в дизайнере
            btnLogin.Click += btnLogin_Click;
        }

        // Добавляем недостающий метод, на который ругается ошибка
        private void AuthForm_Load(object sender, EventArgs e)
        {
            // Можно оставить пустым или добавить код инициализации
        }

        // Переименовываем метод чтобы совпадало с дизайнером
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            // Проверка на пустые поля
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка логина и пароля в БД
            if (CheckCredentials(login, password))
            {
                // Успешная авторизация
                TableViewForm mainForm = new TableViewForm();
                mainForm.Show();
                this.Hide(); // Скрываем форму авторизации
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!",
                              "Ошибка авторизации",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);

                txtPassword.Text = ""; // Очищаем поле пароля
                txtLogin.Focus(); // Возвращаем фокус в поле логина
            }
        }

        private bool CheckCredentials(string login, string password)
        {
            try
            {
                // ДОЛЖНО РАБОТАТЬ - твоя версия Office!
                string connectionString =
                    @"Provider=Microsoft.ACE.OLEDB.16.0;" +
                    @"Data Source=C:\Users\Никита\Desktop\УП\AttendanceSystem\Database.accdb;";

                using (var connection = new System.Data.OleDb.OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM Users WHERE Login = @login AND Password = @password";

                    using (var command = new System.Data.OleDb.OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", login);
                        command.Parameters.AddWithValue("@password", password);

                        int count = (int)command.ExecuteScalar();
                        MessageBox.Show($"Найдено: {count} пользователей");
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\nВерсия Office: 2024 (16.0)");
                return false;
            }
        }

        // Закрыть приложение при закрытии формы
        private void AuthForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}