using ScheduleStudent.Core;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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

namespace ScheduleStudent
{
    /// <summary>
    /// Логика взаимодействия для JournalWindow.xaml
    /// </summary>
    public partial class JournalWindow : Window
    {
        public JournalWindow()
        {
            InitializeComponent();
            Journal journal = new Journal();
            JournalDataGrid.ItemsSource = App.Db.Journals.ToList();
            JournalDataGrid.DataContext = journal;
            stackJour = new StackPanel();
            StudentComboBox.ItemsSource = App.Db.Students.Where(s => s.IsDeleted == true).ToList();
            SubjectComboBox.ItemsSource = App.Db.Subjects.Where(s => s.IsDeleted == true).ToList();

            Loaded += OnLoaded;

        }
        Journal selectedJl = null;
        private void JournalDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (JournalDataGrid.SelectedItem == null) return;

            selectedJl = (Journal)JournalDataGrid.SelectedItem;

            // Заполняем поля формы
            StudentComboBox.Text = selectedJl.StudentSurname;
            SubjectComboBox.Text = selectedJl.SubjectName;
            DatePicker.Text = selectedJl.Date;
            GradeTextBox.Text = selectedJl.Date;

            // Устанавливаем выбранные элементы в ComboBox
            SubjectComboBox.SelectedItem = App.Db.Subjects.FirstOrDefault(s => s.SubjectId == selectedJl.IdSubject);
            StudentComboBox.SelectedItem = App.Db.Students.FirstOrDefault(c => c.StudentId == selectedJl.IdStudent);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectComboBox.SelectedItem == null || StudentComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите предмет и студента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedSubject = (Subjects)SubjectComboBox.SelectedItem;
            var selectedStudent = (Students)StudentComboBox.SelectedItem;

            // Проверяем и преобразуем оценку в int
            if (!int.TryParse(GradeTextBox.Text, out int grade))
            {
                MessageBox.Show("Введите корректное число для оценки!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newJournal = new Journal
            {
                StudentSurname = selectedStudent.Surname, 
                SubjectName = selectedSubject.SubTitle, 
                Date = DatePicker.Text,
                Grade = grade, // Привязываем преобразованное значение
                IdSubject = selectedSubject.SubjectId, 
                IdStudent = selectedStudent.StudentId, 
                IsDeleted = true,
            };

            App.Db.Journals.Add(newJournal);
            App.Db.SaveChanges();

            // Обновляем DataGrid
            JournalDataGrid.ItemsSource = null;
            JournalDataGrid.ItemsSource = App.Db.Journals.Local.ToBindingList();
        }


        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedJl == null) return;

            if (MessageBox.Show("Вы уверены?", "Удалить запись?", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;


            selectedJl.IsDeleted = false;

            // Сохраняем изменения в базе данных
            App.Db.SaveChanges();

            // Обновляем DataGrid
            JournalDataGrid.ItemsSource = null;
            JournalDataGrid.ItemsSource = App.Db.Journals.Local.ToBindingList();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedJl != null)
            {
                selectedJl.StudentSurname = StudentComboBox.Text;
                selectedJl.SubjectName = SubjectComboBox.Text;
                selectedJl.Date = DatePicker.Text;
                if (int.TryParse(GradeTextBox.Text, out int grade))
                {
                    selectedJl.Grade = grade;
                }
                else
                {
                    MessageBox.Show("Введите корректное число!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                selectedJl.IsDeleted = true;



                if (StudentComboBox.SelectedItem != null)
                    selectedJl.IdStudent = ((Students)StudentComboBox.SelectedItem).StudentId;
                if (SubjectComboBox.SelectedItem != null)
                    selectedJl.IdSubject = ((Subjects)SubjectComboBox.SelectedItem).SubjectId;

                // Сохраняем изменения
                App.Db.SaveChanges();

                // Обновляем DataGrid
                JournalDataGrid.ItemsSource = null;
                JournalDataGrid.ItemsSource = App.Db.Journals.Local.ToBindingList();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
              Close();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {

            FiltrationContext();
        }
        private void textFilterChanged(object sender, TextChangedEventArgs e) => FiltrationContext();

        private void FiltrationContext()
        {
            JournalDataGrid.ItemsSource = null;
            JournalDataGrid.ItemsSource = App.Db.Journals.Where(Filter).ToList();
        }

        private bool Filter(Journal p)
        {
            if (p == null) return false;

            return !((!string.IsNullOrWhiteSpace(SearchTextBox.Text) && p.StudentSurname != null && !p.StudentSurname.Trim().Contains((SearchTextBox.Text.Trim()))));

        }
    }
}
