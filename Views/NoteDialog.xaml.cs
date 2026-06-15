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
    public partial class NoteDialog : Window
    {
        private int _noteId = 0;
        private bool _isEdit = false;

        public NoteDialog(DateTime selectedDate)
        {
            InitializeComponent();
            _isEdit = false;
            Title = "Новая заметка";
            dpNoteDate.SelectedDate = selectedDate;
        }

        public NoteDialog(int noteId, DateTime noteDate, string noteTime, string noteText, string noteType)
        {
            InitializeComponent();
            _noteId = noteId;
            _isEdit = true;
            Title = "Редактирование заметки";

            dpNoteDate.SelectedDate = noteDate;
            txtNoteTime.Text = noteTime;
            txtNoteText.Text = noteText;

            if (noteType == "Public")
                cmbNoteType.SelectedIndex = 1;
            else
                cmbNoteType.SelectedIndex = 0;

            // Если заметка публичная и не админ, блокируем изменение типа
            if (noteType == "Public" && LoginWindow.CurrentUserRole != "Administrator")
            {
                cmbNoteType.IsEnabled = false;
                txtInfo.Text = "⚠️ Публичные заметки может редактировать только администратор";
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!dpNoteDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNoteText.Text))
            {
                MessageBox.Show("Введите текст заметки", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                DateTime noteDate = dpNoteDate.SelectedDate.Value;
                string noteTime = string.IsNullOrEmpty(txtNoteTime.Text) ? "NULL" : $"'{txtNoteTime.Text}'";
                string noteText = txtNoteText.Text.Replace("'", "''");
                string noteType = ((System.Windows.Controls.ComboBoxItem)cmbNoteType.SelectedItem).Tag.ToString();
                int authorId = LoginWindow.CurrentUserID;

                if (_isEdit)
                {
                    string query = $@"UPDATE CalendarNotes SET 
                                    NoteDate = '{noteDate:yyyy-MM-dd}',
                                    NoteTime = {noteTime},
                                    NoteText = '{noteText}',
                                    NoteType = '{noteType}',
                                    UpdatedAt = GETDATE()
                                    WHERE NoteID = {_noteId}";

                    DatabaseHelper.ExecuteNonQuery(query);
                    MessageBox.Show("Заметка обновлена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    string query = $@"INSERT INTO CalendarNotes (NoteDate, NoteTime, NoteText, AuthorID, NoteType, CreatedAt, UpdatedAt)
                                    VALUES ('{noteDate:yyyy-MM-dd}', {noteTime}, '{noteText}', {authorId}, '{noteType}', GETDATE(), GETDATE())";

                    DatabaseHelper.ExecuteNonQuery(query);
                    MessageBox.Show("Заметка добавлена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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