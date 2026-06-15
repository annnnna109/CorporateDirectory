using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using CorporateDirectory.Data;

namespace CorporateDirectory.Views
{
    public partial class LoginWindow : Window
    {
        public static int CurrentUserID { get; set; }
        public static string CurrentUserRole { get; set; }
        public static string CurrentUserName { get; set; }
        public static string CurrentUserLogin { get; set; }

        public LoginWindow()
        {
            InitializeComponent();

            // Подписываем события после инициализации компонентов
            this.Loaded += LoginWindow_Loaded;
        }

        private void LoginWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Подписываемся на событие клика
            btnLogin.Click += BtnLogin_Click;

            // Подписываемся на нажатие Enter
            txtLogin.KeyDown += (s, ev) => { if (ev.Key == Key.Enter) Login(); };
            txtPassword.KeyDown += (s, ev) => { if (ev.Key == Key.Enter) Login(); };
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            await Login();
        }

        private async Task Login()
        {
            try
            {
                string login = txtLogin.Text.Trim();
                string password = txtPassword.Password;

                if (string.IsNullOrEmpty(login))
                {
                    ShowStatus("Введите логин");
                    return;
                }

                if (string.IsNullOrEmpty(password))
                {
                    ShowStatus("Введите пароль");
                    return;
                }

                btnLogin.IsEnabled = false;
                ShowStatus("Проверка...", "#FF9800");

                // Запрос к базе данных
                string query = @"SELECT e.EmployeeID, e.LastName, e.FirstName, e.MiddleName, 
                                        e.Email, e.MobilePhone, e.WorkPhone, e.Login, e.PasswordHash,
                                        r.RoleName, r.RoleID
                                FROM Employees e
                                INNER JOIN Roles r ON e.RoleID = r.RoleID
                                WHERE e.Login = @Login AND e.IsActive = 1";

                var parameters = new[] {
                    new SqlParameter("@Login", login)
                };

                DataTable result = DatabaseHelper.ExecuteQuery(query, parameters);

                if (result.Rows.Count == 0)
                {
                    ShowStatus("Неверный логин");
                    btnLogin.IsEnabled = true;
                    return;
                }

                var row = result.Rows[0];
                string storedHash = row["PasswordHash"]?.ToString() ?? "";

                // Проверка пароля 
                // if (storedHash != password)
                // {
                //     ShowStatus("Неверный пароль");
                //     btnLogin.IsEnabled = true;
                //     return;
                // }

                CurrentUserID = Convert.ToInt32(row["EmployeeID"]);
                CurrentUserRole = row["RoleName"].ToString();
                CurrentUserName = $"{row["LastName"]} {row["FirstName"]}";
                CurrentUserLogin = row["Login"].ToString();

                ShowStatus("Успешно! Загрузка...", "#4CAF50");

                await Task.Delay(500);

                // Открываем главное окно
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();

                // Закрываем окно входа
                this.Close();
            }
            catch (Exception ex)
            {
                ShowStatus($"Ошибка: {ex.Message}");
                btnLogin.IsEnabled = true;
            }
        }

        private void ShowStatus(string message, string color = "#E53935")
        {
            txtStatus.Text = message;

            try
            {
                var brush = new System.Windows.Media.SolidColorBrush(
                    (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
                txtStatus.Foreground = brush;
            }
            catch
            {
                txtStatus.Foreground = System.Windows.Media.Brushes.Red;
            }

            txtStatus.Visibility = Visibility.Visible;
        }
    }
}