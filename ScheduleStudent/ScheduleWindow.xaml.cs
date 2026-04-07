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
    /// Логика взаимодействия для ScheduleWindow.xaml
    /// </summary>
    public partial class ScheduleWindow : Window
    {
        public ScheduleWindow()
        {
            InitializeComponent();
            Schedules schedules = new Schedules();
            ScheduleDataGrid.ItemsSource = App.Db.Schedules.ToList();
            ScheduleDataGrid.DataContext = schedules;
            stackSchedule = new StackPanel();

            ClassComboBox.ItemsSource = App.Db.Classes.Where(s => s.IsDeleted == true).ToList();
            SubjectComboBox.ItemsSource = App.Db.Subjects.Where(s => s.IsDeleted == true).ToList();
            TeacherComboBox.ItemsSource = App.Db.Teachers.Where(s => s.IsDeleted == true).ToList();

             Loaded += OnLoaded;

        }

        Schedules selectedTs = null;
        private void ScheduleDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ScheduleDataGrid.SelectedItem == null) return;

            selectedTs = (Schedules)ScheduleDataGrid.SelectedItem;

            // Заполняем поля формы
            ScheduleDatePicker.Text = selectedTs.Date;
            

            // Устанавливаем выбранные элементы в ComboBox
            SubjectComboBox.SelectedItem = App.Db.Subjects.FirstOrDefault(s => s.SubjectId == selectedTs.IdSubject);
            ClassComboBox.SelectedItem = App.Db.Classes.FirstOrDefault(c => c.ClassId == selectedTs.IdClass);
            TeacherComboBox.SelectedItem = App.Db.Teachers.FirstOrDefault(c => c.TeacherId == selectedTs.IdTeacher);
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectComboBox.SelectedItem == null || ClassComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите предмет, класс и усителя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedSubject = (Subjects)SubjectComboBox.SelectedItem;
            var selectedClass = (Classes)ClassComboBox.SelectedItem;
            var selectedTeacher = (Teachers)TeacherComboBox.SelectedItem;

            var newSchedule = new Schedules
            {
                Date = ScheduleDatePicker.Text,
                
                IdSubject = selectedSubject.SubjectId,
                IdClass = selectedClass.ClassId,
                IdTeacher = selectedTeacher.TeacherId,
                Subject = selectedSubject, // Привязка объекта предмета
                Class = selectedClass, // Привязка объекта класса
                Teacher = selectedTeacher, 
                
                IsDeleted = true
            };

            App.Db.Schedules.Add(newSchedule);
            App.Db.SaveChanges();

            // Обновляем DataGrid
            ScheduleDataGrid.ItemsSource = null;
            ScheduleDataGrid.ItemsSource = App.Db.Schedules.Local.ToBindingList();
        }
       

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTs == null) return;

            if (MessageBox.Show("Вы уверены?", "Удалить запись?", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;


            selectedTs.IsDeleted = false;

            // Сохраняем изменения в базе данных
            App.Db.SaveChanges();

            // Обновляем DataGrid
            ScheduleDataGrid.ItemsSource = null;
            ScheduleDataGrid.ItemsSource = App.Db.Schedules.Local.ToBindingList();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTs != null)
            {
                selectedTs.Date = ScheduleDatePicker.Text;
                
                selectedTs.IsDeleted = true;


                // Обновляем связь с предметом и классом
                if (SubjectComboBox.SelectedItem != null)
                    selectedTs.IdSubject = ((Subjects)SubjectComboBox.SelectedItem).SubjectId;

                if (ClassComboBox.SelectedItem != null)
                    selectedTs.IdClass = ((Classes)ClassComboBox.SelectedItem).ClassId;

                if (TeacherComboBox.SelectedItem != null)
                    selectedTs.IdTeacher = ((Teachers)TeacherComboBox.SelectedItem).TeacherId;

                // Сохраняем изменения
                App.Db.SaveChanges();

                // Обновляем DataGrid
                ScheduleDataGrid.ItemsSource = null;
                ScheduleDataGrid.ItemsSource = App.Db.Schedules.Local.ToBindingList();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void SubjectComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SubjectComboBox.SelectedItem == null) return;

            var selectedSubject = (Subjects)SubjectComboBox.SelectedItem;

            // Загружаем учителей, которые преподают выбранный предмет
            TeacherComboBox.ItemsSource = App.Db.Teachers.Where(t => t.IdSubjects == selectedSubject.SubjectId).ToList();
            TeacherComboBox.DisplayMemberPath = "Surname"; // Отображаем фамилию учителя
        }

        private void TeacherComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TeacherComboBox.SelectedItem == null) return;

            var selectedTeacher = (Teachers)TeacherComboBox.SelectedItem;

            // Загружаем предмет, который преподает выбранный учитель
            SubjectComboBox.ItemsSource = App.Db.Subjects.Where(s => s.SubjectId == selectedTeacher.IdSubjects).ToList();
            SubjectComboBox.DisplayMemberPath = "SubTitle"; // Отображаем название предмета
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            // Очистка ComboBox
            ClassComboBox.SelectedItem = null;
            SubjectComboBox.SelectedItem = null;
            TeacherComboBox.SelectedItem = null;

            // Очистка DatePicker
            ScheduleDatePicker.SelectedDate = null;

            // Принудительное обновление привязки
            ClassComboBox.ItemsSource = null;
            ClassComboBox.ItemsSource = App.Db.Classes.ToList();

            SubjectComboBox.ItemsSource = null;
            SubjectComboBox.ItemsSource = App.Db.Subjects.ToList();

            TeacherComboBox.ItemsSource = null;
            TeacherComboBox.ItemsSource = App.Db.Teachers.ToList();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {

            FiltrationContext();
        }
        private void textFilterChanged(object sender, TextChangedEventArgs e) => FiltrationContext();

        private void FiltrationContext()
        {
            ScheduleDataGrid.ItemsSource = null;
            ScheduleDataGrid.ItemsSource = App.Db.Schedules.Where(Filter).ToList();
        }

        private bool Filter(Schedules p)
        {
            if (p == null) return false;

            return !((!string.IsNullOrWhiteSpace(SearchTextBox.Text) && p.TeacherSurname != null && !p.TeacherSurname.Trim().Contains((SearchTextBox.Text.Trim()))));

        }
    }
}
