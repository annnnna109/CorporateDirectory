using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data;
using CorporateDirectory.Data;
using CorporateDirectory.Models;
namespace CorporateDirectory.Views
{
    public partial class MainWindow : Window
    {
        private DataTable employeesData;
        private DataTable newsData;

        public MainWindow()
        {
            InitializeComponent();

            Loaded += MainWindow_Loaded;

            // Проверка прав администратора
            if (LoginWindow.CurrentUserRole == "Administrator")
            {
                btnAddEmployee.Visibility = Visibility.Visible;
                btnAddNews.Visibility = Visibility.Visible;
            }

            txtUserInfo.Text = $"{LoginWindow.CurrentUserName} ({LoginWindow.CurrentUserRole})";

            LoadDepartmentFilter();
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadEmployees();
            await LoadNews();
            calendar.SelectedDate = DateTime.Today;
            await LoadNotes();
        }

        private void LoadDepartmentFilter()
        {
            try
            {
                string query = "SELECT DepartmentID, DepartmentName FROM Departments WHERE IsActive = 1 ORDER BY DepartmentName";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                cmbDepartmentFilter.Items.Clear();
                cmbDepartmentFilter.Items.Add("Все отделы");

                foreach (DataRow row in dt.Rows)
                {
                    cmbDepartmentFilter.Items.Add(row["DepartmentName"].ToString());
                }

                cmbDepartmentFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                txtStatusBar.Text = $"Ошибка загрузки отделов: {ex.Message}";
            }
        }

        private async System.Threading.Tasks.Task LoadEmployees()
        {
            try
            {
                string query = @"SELECT e.EmployeeID, e.LastName, e.FirstName, e.MiddleName, 
                                        e.BirthDate, e.WorkPhone, e.MobilePhone, e.Email, e.Login,
                                        p.PositionName, d.DepartmentName, r.RoleName
                                FROM Employees e
                                INNER JOIN Positions p ON e.PositionID = p.PositionID
                                INNER JOIN Departments d ON e.DepartmentID = d.DepartmentID
                                INNER JOIN Roles r ON e.RoleID = r.RoleID
                                WHERE e.IsActive = 1
                                ORDER BY e.LastName";

                employeesData = DatabaseHelper.ExecuteQuery(query);
                dgEmployees.ItemsSource = employeesData.DefaultView;

                // меню для администратора
                if (LoginWindow.CurrentUserRole == "Administrator")
                {
                    AddContextMenuToDataGrid();
                }

                txtStatusBar.Text = $"Загружено сотрудников: {employeesData.Rows.Count}";
            }
            catch (Exception ex)
            {
                txtStatusBar.Text = $"Ошибка загрузки: {ex.Message}";
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddContextMenuToDataGrid()
        {
            // Создаем контекстное меню
            ContextMenu cm = new ContextMenu();

            MenuItem editItem = new MenuItem();
            editItem.Header = "✏️ Редактировать сотрудника";
            editItem.Click += (s, e) => {
                if (dgEmployees.SelectedItem != null)
                {
                    DataRowView row = (DataRowView)dgEmployees.SelectedItem;
                    int employeeId = Convert.ToInt32(row["EmployeeID"]);
                    var dialog = new EmployeeDialog(employeeId);
                    if (dialog.ShowDialog() == true)
                    {
                        LoadEmployees();
                    }
                }
            };

            MenuItem deleteItem = new MenuItem();
            deleteItem.Header = "🗑️ Удалить сотрудника";
            deleteItem.Click += async (s, e) => {
                if (dgEmployees.SelectedItem != null)
                {
                    DataRowView row = (DataRowView)dgEmployees.SelectedItem;
                    int employeeId = Convert.ToInt32(row["EmployeeID"]);
                    string employeeName = row["LastName"].ToString();

                    if (employeeId == LoginWindow.CurrentUserID)
                    {
                        MessageBox.Show("Нельзя удалить самого себя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (MessageBox.Show($"Удалить сотрудника {employeeName}?", "Подтверждение",
                        MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        try
                        {
                            string query = $"UPDATE Employees SET IsActive = 0 WHERE EmployeeID = {employeeId}";
                            DatabaseHelper.ExecuteNonQuery(query);
                            await LoadEmployees();
                            txtStatusBar.Text = "Сотрудник удален";
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            };

            cm.Items.Add(editItem);
            cm.Items.Add(deleteItem);
            dgEmployees.ContextMenu = cm;
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (employeesData == null) return;

            string searchText = txtSearch.Text.ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                dgEmployees.ItemsSource = employeesData.DefaultView;
                txtStatusBar.Text = $"Найдено: {employeesData.Rows.Count} сотрудников";
                return;
            }

            DataTable filtered = employeesData.Clone();

            foreach (DataRow row in employeesData.Rows)
            {
                string lastName = row["LastName"].ToString().ToLower();
                string firstName = row["FirstName"].ToString().ToLower();

                if (lastName.Contains(searchText) || firstName.Contains(searchText))
                {
                    filtered.ImportRow(row);
                }
            }

            dgEmployees.ItemsSource = filtered.DefaultView;
            txtStatusBar.Text = $"Найдено: {filtered.Rows.Count} сотрудников";
        }

        private void CmbDepartmentFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (employeesData == null) return;

            string selectedDept = cmbDepartmentFilter.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedDept) || selectedDept == "Все отделы")
            {
                dgEmployees.ItemsSource = employeesData.DefaultView;
                txtStatusBar.Text = $"Найдено: {employeesData.Rows.Count} сотрудников";
                return;
            }

            DataTable filtered = employeesData.Clone();

            foreach (DataRow row in employeesData.Rows)
            {
                string deptName = row["DepartmentName"].ToString();

                if (deptName == selectedDept)
                {
                    filtered.ImportRow(row);
                }
            }

            dgEmployees.ItemsSource = filtered.DefaultView;
            txtStatusBar.Text = $"Найдено: {filtered.Rows.Count} сотрудников";
        }

        private void BtnClearFilter_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            cmbDepartmentFilter.SelectedIndex = 0;
        }

        private async System.Threading.Tasks.Task LoadNews()
        {
            try
            {
                string query = @"SELECT NewsID, Title, PublishDate, Content, IsImportant
                                FROM News 
                                WHERE IsActive = 1 
                                ORDER BY IsImportant DESC, PublishDate DESC";

                newsData = DatabaseHelper.ExecuteQuery(query);
                lbNews.ItemsSource = newsData.DefaultView;

                txtStatusBar.Text = $"Загружено новостей: {newsData.Rows.Count}";

                // Очищаем просмотр
                txtNewsTitle.Text = "";
                txtNewsDate.Text = "";
                txtNewsContent.Text = "";
                newsImportantBadge.Visibility = Visibility.Collapsed;
                txtNoNews.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                txtStatusBar.Text = $"Ошибка загрузки новостей: {ex.Message}";
            }
        }

        private void LbNews_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (lbNews.SelectedItem != null)
                {
                    var row = (DataRowView)lbNews.SelectedItem;

                    string title = row["Title"]?.ToString() ?? "";
                    string content = row["Content"]?.ToString() ?? "";
                    DateTime publishDate = Convert.ToDateTime(row["PublishDate"]);
                    bool isImportant = Convert.ToBoolean(row["IsImportant"]);

                    // Заголовок
                    txtNewsTitle.Text = title;

                    // Дата
                    txtNewsDate.Text = publishDate.ToString("dd MMMM yyyy HH:mm");

                    // Содержание
                    txtNewsContent.Text = content;

                    // Пометка важности
                    newsImportantBadge.Visibility = isImportant ? Visibility.Visible : Visibility.Collapsed;

                    // Скрываем сообщение "нет новости"
                    txtNoNews.Visibility = Visibility.Collapsed;
                }
                else
                {
                    txtNewsTitle.Text = "";
                    txtNewsDate.Text = "";
                    txtNewsContent.Text = "";
                    newsImportantBadge.Visibility = Visibility.Collapsed;
                    txtNoNews.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                txtStatusBar.Text = $"Ошибка: {ex.Message}";
            }
        }

        private async void Calendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            await LoadNotes();
        }

        private async System.Threading.Tasks.Task LoadNotes()
        {
            try
            {
                if (calendar.SelectedDate.HasValue)
                {
                    DateTime date = calendar.SelectedDate.Value;
                    int userId = LoginWindow.CurrentUserID;

                    txtSelectedDate.Text = date.ToString("dd MMMM yyyy");

                    string query = $@"SELECT NoteID, NoteTime, NoteText, NoteType, AuthorID
                                    FROM CalendarNotes 
                                    WHERE NoteDate = '{date:yyyy-MM-dd}'
                                    AND (NoteType = 'Public' OR AuthorID = {userId})
                                    ORDER BY NoteTime";

                    DataTable dt = DatabaseHelper.ExecuteQuery(query);

                    // Добавляем колонку IsAuthor
                    dt.Columns.Add("IsAuthor", typeof(bool));
                    foreach (DataRow row in dt.Rows)
                    {
                        int authorId = Convert.ToInt32(row["AuthorID"]);
                        row["IsAuthor"] = (authorId == userId);

                        if (row["NoteTime"] != DBNull.Value && row["NoteTime"] != null)
                        {
                            TimeSpan time = (TimeSpan)row["NoteTime"];
                            row["NoteTime"] = time.ToString(@"hh\:mm");
                        }
                        else
                        {
                            row["NoteTime"] = "";
                        }
                    }

                    notesControl.ItemsSource = dt.DefaultView;
                    txtNoNotes.Visibility = dt.Rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
                    txtStatusBar.Text = $"Заметок на {date:dd.MM.yyyy}: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                txtStatusBar.Text = $"Ошибка загрузки заметок: {ex.Message}";
            }
        }

        private void BtnAddEmployee_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new EmployeeDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadEmployees();
            }
        }

        private void BtnEditProfile_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new EmployeeDialog(LoginWindow.CurrentUserID, true);
            if (dialog.ShowDialog() == true)
            {
                LoadEmployees();
                txtUserInfo.Text = $"{LoginWindow.CurrentUserName} ({LoginWindow.CurrentUserRole})";
                txtStatusBar.Text = "Профиль обновлен";
            }
        }

        private void BtnAddNews_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NewsDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadNews();
            }
        }

        private void BtnAddNote_Click(object sender, RoutedEventArgs e)
        {
            if (!calendar.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату в календаре", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new NoteDialog(calendar.SelectedDate.Value);
            if (dialog.ShowDialog() == true)
            {
                LoadNotes();
            }
        }

        private void BtnEditNote_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is DataRowView row)
            {
                int noteId = Convert.ToInt32(row["NoteID"]);
                DateTime noteDate = calendar.SelectedDate.Value;
                string noteTime = row["NoteTime"]?.ToString() ?? "";
                string noteText = row["NoteText"]?.ToString() ?? "";
                string noteType = row["NoteType"]?.ToString() ?? "Personal";

                var dialog = new NoteDialog(noteId, noteDate, noteTime, noteText, noteType);
                if (dialog.ShowDialog() == true)
                {
                    LoadNotes();
                }
            }
        }

        private async void BtnDeleteNote_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is DataRowView row)
            {
                int noteId = Convert.ToInt32(row["NoteID"]);

                if (MessageBox.Show("Удалить эту заметку?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        string query = $"DELETE FROM CalendarNotes WHERE NoteID = {noteId}";
                        DatabaseHelper.ExecuteNonQuery(query);
                        await LoadNotes();
                        txtStatusBar.Text = "Заметка удалена";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}