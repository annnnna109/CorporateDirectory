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

namespace CorporateDirectory.Views
{
    public partial class EmployeeDialog : Window
    {
        private int _employeeId = 0;
        private bool _isEdit = false;
        private bool _isProfileMode = false;

        // Режим профиля 
        public EmployeeDialog(int employeeId, bool isProfileMode = false)
        {
            InitializeComponent();
            _employeeId = employeeId;
            _isEdit = true;
            _isProfileMode = isProfileMode;

            LoadComboBoxes();
            LoadEmployeeData();

            if (isProfileMode)
            {
                Title = "Мой профиль";
                txtLogin.IsEnabled = false;
                cmbRole.Visibility = Visibility.Collapsed;
                txtPassword.Visibility = Visibility.Collapsed;
            }
            else
            {
                Title = "Редактирование сотрудника";
            }
        }

        // Режим добавления (администратор)
        public EmployeeDialog()
        {
            InitializeComponent();
            _isEdit = false;
            Title = "Добавление сотрудника";
            LoadComboBoxes();
            dpBirthDate.SelectedDate = DateTime.Now.AddYears(-25);
        }

        private void LoadComboBoxes()
        {
            try
            {
                // Должности
                string positionsQuery = "SELECT PositionID, PositionName FROM Positions WHERE IsActive = 1 ORDER BY PositionName";
                DataTable positionsDt = DatabaseHelper.ExecuteQuery(positionsQuery);
                cmbPosition.DisplayMemberPath = "PositionName";
                cmbPosition.SelectedValuePath = "PositionID";
                cmbPosition.ItemsSource = positionsDt.DefaultView;

                // Отделы
                string deptsQuery = "SELECT DepartmentID, DepartmentName FROM Departments WHERE IsActive = 1 ORDER BY DepartmentName";
                DataTable deptsDt = DatabaseHelper.ExecuteQuery(deptsQuery);
                cmbDepartment.DisplayMemberPath = "DepartmentName";
                cmbDepartment.SelectedValuePath = "DepartmentID";
                cmbDepartment.ItemsSource = deptsDt.DefaultView;

                // Роли
                string rolesQuery = "SELECT RoleID, RoleName FROM Roles";
                DataTable rolesDt = DatabaseHelper.ExecuteQuery(rolesQuery);
                cmbRole.DisplayMemberPath = "RoleName";
                cmbRole.SelectedValuePath = "RoleID";
                cmbRole.ItemsSource = rolesDt.DefaultView;
                if (cmbRole.Items.Count > 0)
                    cmbRole.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}");
            }
        }

        private void LoadEmployeeData()
        {
            try
            {
                string query = $"SELECT * FROM Employees WHERE EmployeeID = {_employeeId}";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    txtLastName.Text = row["LastName"].ToString();
                    txtFirstName.Text = row["FirstName"].ToString();
                    txtMiddleName.Text = row["MiddleName"].ToString();

                    if (row["BirthDate"] != DBNull.Value)
                        dpBirthDate.SelectedDate = Convert.ToDateTime(row["BirthDate"]);

                    cmbPosition.SelectedValue = row["PositionID"];
                    cmbDepartment.SelectedValue = row["DepartmentID"];
                    txtWorkPhone.Text = row["WorkPhone"].ToString();
                    txtMobilePhone.Text = row["MobilePhone"].ToString();
                    txtEmail.Text = row["Email"].ToString();
                    txtLogin.Text = row["Login"].ToString();

                    if (row["RoleID"] != DBNull.Value)
                        cmbRole.SelectedValue = row["RoleID"];

                    if (_isProfileMode)
                    {
                        cmbRole.Visibility = Visibility.Collapsed;
                        txtPassword.Visibility = Visibility.Collapsed;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введите фамилию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbPosition.SelectedValue == null)
            {
                MessageBox.Show("Выберите должность", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbDepartment.SelectedValue == null)
            {
                MessageBox.Show("Выберите отдел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMobilePhone.Text))
            {
                MessageBox.Show("Введите мобильный телефон", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Введите Email", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_isEdit)
                {
                    // Обновление существующего сотрудника
                    string middleName = string.IsNullOrEmpty(txtMiddleName.Text) ? "NULL" : $"'{txtMiddleName.Text.Replace("'", "''")}'";
                    string workPhone = string.IsNullOrEmpty(txtWorkPhone.Text) ? "NULL" : $"'{txtWorkPhone.Text.Replace("'", "''")}'";

                    string query = $@"UPDATE Employees SET 
                                    LastName = '{txtLastName.Text.Replace("'", "''")}',
                                    FirstName = '{txtFirstName.Text.Replace("'", "''")}',
                                    MiddleName = {middleName},
                                    BirthDate = '{dpBirthDate.SelectedDate:yyyy-MM-dd}',
                                    PositionID = {cmbPosition.SelectedValue},
                                    DepartmentID = {cmbDepartment.SelectedValue},
                                    WorkPhone = {workPhone},
                                    MobilePhone = '{txtMobilePhone.Text.Replace("'", "''")}',
                                    Email = '{txtEmail.Text.Replace("'", "''")}',
                                    Login = '{txtLogin.Text.Replace("'", "''")}',
                                    LastModified = GETDATE()";

                    // Если администратор и не режим профиля, можно изменить роль
                    if (!_isProfileMode && cmbRole.SelectedValue != null && cmbRole.Visibility == Visibility.Visible)
                    {
                        query += $", RoleID = {cmbRole.SelectedValue}";
                    }

                    query += $" WHERE EmployeeID = {_employeeId}";

                    DatabaseHelper.ExecuteNonQuery(query);
                    MessageBox.Show("Данные обновлены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Проверка уникальности логина
                    string checkQuery = $"SELECT COUNT(*) FROM Employees WHERE Login = '{txtLogin.Text.Replace("'", "''")}'";
                    int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery));
                    if (count > 0)
                    {
                        MessageBox.Show("Такой логин уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtPassword.Password))
                    {
                        MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    int roleId = cmbRole.SelectedValue != null ? Convert.ToInt32(cmbRole.SelectedValue) : 1;
                    string middleName = string.IsNullOrEmpty(txtMiddleName.Text) ? "NULL" : $"'{txtMiddleName.Text.Replace("'", "''")}'";
                    string workPhone = string.IsNullOrEmpty(txtWorkPhone.Text) ? "NULL" : $"'{txtWorkPhone.Text.Replace("'", "''")}'";

                    string query = $@"INSERT INTO Employees 
                                    (LastName, FirstName, MiddleName, BirthDate, PositionID, DepartmentID, 
                                     WorkPhone, MobilePhone, Email, Login, PasswordHash, PasswordSalt, RoleID, IsActive, HireDate, LastModified)
                                    VALUES (
                                    '{txtLastName.Text.Replace("'", "''")}',
                                    '{txtFirstName.Text.Replace("'", "''")}',
                                    {middleName},
                                    '{dpBirthDate.SelectedDate:yyyy-MM-dd}',
                                    {cmbPosition.SelectedValue},
                                    {cmbDepartment.SelectedValue},
                                    {workPhone},
                                    '{txtMobilePhone.Text.Replace("'", "''")}',
                                    '{txtEmail.Text.Replace("'", "''")}',
                                    '{txtLogin.Text.Replace("'", "''")}',
                                    '{txtPassword.Password}',
                                    'salt', {roleId}, 1, GETDATE(), GETDATE())";

                    DatabaseHelper.ExecuteNonQuery(query);
                    MessageBox.Show("Сотрудник добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}