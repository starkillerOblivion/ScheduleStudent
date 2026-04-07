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
    /// Логика взаимодействия для TeacherWindow.xaml
    /// </summary>
    public partial class TeacherWindow : Window
    {
        public TeacherWindow()
        {
            InitializeComponent();
            Teachers teachers = new Teachers();
            TeacherDataGrid.ItemsSource = App.Db.Teachers.ToList();
            TeacherDataGrid.DataContext = teachers;
            stackTeacher = new StackPanel();

            SubjectComboBox.ItemsSource = App.Db.Subjects.Where(s => s.IsDeleted == true).ToList();

            Loaded += OnLoaded;
        }

        Teachers selectedTr = null;

        private void TeacherDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TeacherDataGrid.SelectedItem == null) return;

            selectedTr = (Teachers)TeacherDataGrid.SelectedItem;

            // Заполняем поля формы
            SurnameTextBox.Text = selectedTr.Surname;
            NameTextBox.Text = selectedTr.Name;
            PatronymicTextBox.Text = selectedTr.Patronymic;


            // Устанавливаем выбранные элементы в ComboBox
            SubjectComboBox.SelectedItem = App.Db.Subjects.FirstOrDefault(s => s.SubjectId == selectedTr.IdSubjects);
           

        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите предмет!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedSubject = (Subjects)SubjectComboBox.SelectedItem;

            var newTeacher = new Teachers
            {
                Surname = SurnameTextBox.Text,
                Name = NameTextBox.Text,
                Patronymic = PatronymicTextBox.Text,
                IdSubjects = selectedSubject.SubjectId, // Привязываем ID предмета
                Subject = selectedSubject, // Привязываем объект предмета
                IsDeleted = true // Запись активна
            };

            App.Db.Teachers.Add(newTeacher);
            App.Db.SaveChanges();

            // Обновляем DataGrid
            TeacherDataGrid.ItemsSource = null;
            TeacherDataGrid.ItemsSource = App.Db.Teachers.Local.ToBindingList();
        }



        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTr == null) return;

            if (MessageBox.Show("Вы уверены?", "Удалить запись?", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;


            selectedTr.IsDeleted = false;

            // Сохраняем изменения в базе данных
            App.Db.SaveChanges();

            // Обновляем DataGrid
            TeacherDataGrid.ItemsSource = null;
            TeacherDataGrid.ItemsSource = App.Db.Teachers.Local.ToBindingList();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTr != null)
            {
                selectedTr.Surname = SurnameTextBox.Text;
                selectedTr.Name = NameTextBox.Text;
                selectedTr.Patronymic = PatronymicTextBox.Text;
                selectedTr.IsDeleted = true;


                // Обновляем связь с предметом
                if (SubjectComboBox.SelectedItem != null)
                {
                    var selectedSubject = (Subjects)SubjectComboBox.SelectedItem;
                    selectedTr.IdSubjects = selectedSubject.SubjectId;
                    selectedTr.Subject = selectedSubject; // Привязываем объект предмета
                }


                // Сохраняем изменения
                App.Db.SaveChanges();

                // Обновляем DataGrid
                TeacherDataGrid.ItemsSource = null;
                TeacherDataGrid.ItemsSource = App.Db.Teachers.Local.ToBindingList();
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
            TeacherDataGrid.ItemsSource = null;
            TeacherDataGrid.ItemsSource = App.Db.Teachers.Where(Filter).ToList();
        }

        private bool Filter(Teachers p)
        {
            if (p == null) return false;

            return !((!string.IsNullOrWhiteSpace(SearchTextBox.Text) && p.Surname != null && !p.Surname.Trim().Contains((SearchTextBox.Text.Trim()))));

        }
    }
}
