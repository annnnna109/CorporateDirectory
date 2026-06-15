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
    public partial class NewsDialog : Window
    {
        private int _newsId = 0;
        private bool _isEdit = false;

        // Конструктор для добавления новой новости
        public NewsDialog()
        {
            InitializeComponent();
            _isEdit = false;
            Title = "📰 Новая новость";
        }

        // Конструктор для редактирования существующей новости
        public NewsDialog(int newsId)
        {
            InitializeComponent();
            _newsId = newsId;
            _isEdit = true;
            Title = "✏️ Редактирование новости";
            LoadNewsData();
        }

        private void LoadNewsData()
        {
            try
            {
                string query = $"SELECT * FROM News WHERE NewsID = {_newsId}";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    txtTitle.Text = row["Title"].ToString();
                    txtContent.Text = row["Content"].ToString();
                    chkImportant.IsChecked = Convert.ToBoolean(row["IsImportant"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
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
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите заголовок новости", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContent.Text))
            {
                MessageBox.Show("Введите содержание новости", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int authorId = LoginWindow.CurrentUserID;
                string title = txtTitle.Text.Replace("'", "''");
                string content = txtContent.Text.Replace("'", "''");
                int isImportant = chkImportant.IsChecked == true ? 1 : 0;

                if (_isEdit)
                {
                    // Обновление существующей новости
                    string query = $@"UPDATE News SET 
                                    Title = '{title}',
                                    Content = '{content}',
                                    IsImportant = {isImportant}
                                    WHERE NewsID = {_newsId}";

                    DatabaseHelper.ExecuteNonQuery(query);
                    MessageBox.Show("Новость обновлена", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Добавление новой новости
                    string query = $@"INSERT INTO News (Title, Content, PublishDate, AuthorID, IsImportant, IsActive, ViewsCount)
                                    VALUES ('{title}', '{content}', GETDATE(), {authorId}, {isImportant}, 1, 0)";

                    DatabaseHelper.ExecuteNonQuery(query);
                    MessageBox.Show("Новость опубликована", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}