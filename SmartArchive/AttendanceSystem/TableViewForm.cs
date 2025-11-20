using System;
using System.Windows.Forms;

namespace AttendanceSystem
{
    public partial class TableViewForm : Form
    {
        public TableViewForm()
        {
            InitializeComponent();
        }

        // Добавляем недостающий метод
        private void TableViewForm_Load(object sender, EventArgs e)
        {
            this.Text = "Учет посещаемости сотрудников";
            AddNavigationButtons();
        }

        private void AddNavigationButtons()
        {
            // Кнопка для таблицы Сотрудники
            Button btnEmployees = new Button();
            btnEmployees.Text = "Сотрудники";
            btnEmployees.Location = new System.Drawing.Point(50, 50);
            btnEmployees.Size = new System.Drawing.Size(120, 40);
            btnEmployees.Click += (s, e) => { ShowTable("Employees"); };
            this.Controls.Add(btnEmployees);

            // Кнопка для таблицы Посещаемость
            Button btnAttendance = new Button();
            btnAttendance.Text = "Посещаемость";
            btnAttendance.Location = new System.Drawing.Point(50, 100);
            btnAttendance.Size = new System.Drawing.Size(120, 40);
            btnAttendance.Click += (s, e) => { ShowTable("Attendance"); };
            this.Controls.Add(btnAttendance);

            // Кнопка для таблицы Отделы
            Button btnDepartments = new Button();
            btnDepartments.Text = "Отделы";
            btnDepartments.Location = new System.Drawing.Point(50, 150);
            btnDepartments.Size = new System.Drawing.Size(120, 40);
            btnDepartments.Click += (s, e) => { ShowTable("Departments"); };
            this.Controls.Add(btnDepartments);

            // Кнопка для таблицы Должности
            Button btnSpecialties = new Button();
            btnSpecialties.Text = "Должности";
            btnSpecialties.Location = new System.Drawing.Point(50, 200);
            btnSpecialties.Size = new System.Drawing.Size(120, 40);
            btnSpecialties.Click += (s, e) => { ShowTable("Specialties"); };
            this.Controls.Add(btnSpecialties);
        }

        private void ShowTable(string tableName)
        {
            MessageBox.Show($"Открываем таблицу: {tableName}");
            // Здесь будет код для отображения таблицы в DataGridView
        }
    }
}