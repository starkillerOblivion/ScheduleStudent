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
using System.Xml.Linq;

namespace ScheduleStudent
{
    /// <summary>
    /// Логика взаимодействия для StudentWindow.xaml
    /// </summary>
    public partial class StudentWindow : Window
    {
        public StudentWindow()
        {
            InitializeComponent();
            Students students = new Students();
            StudentDataGrid.ItemsSource = App.Db.Students.ToList();
            StudentDataGrid.DataContext = students;
            stackStud = new StackPanel();

            ClassComboBox.ItemsSource = App.Db.Classes.Where(s => s.IsDeleted == true).ToList();

            Loaded += OnLoaded;
        }

        Students selectedSt = null;

        private void StudentDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StudentDataGrid.SelectedItem == null) return;

            selectedSt = (Students)StudentDataGrid.SelectedItem;

            // Заполняем поля формы
            SurnameTextBox.Text = selectedSt.Surname;
            NameTextBox.Text = selectedSt.Name;
            PatronymicTextBox.Text = selectedSt.Patronymic;
            BirthdayPicker.Text = selectedSt.Birthday;


            // Устанавливаем выбранные элементы в ComboBox

            ClassComboBox.SelectedItem = App.Db.Classes.FirstOrDefault(c => c.ClassId == selectedSt.IdClass);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClassComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите класс!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            
            var selectedClass = (Classes)ClassComboBox.SelectedItem;

            var newStudent = new Students
            {
               Surname = SurnameTextBox.Text,
                Name = NameTextBox.Text,    
                Patronymic = PatronymicTextBox.Text,
                Birthday = BirthdayPicker.Text,
                IdClass = selectedClass.ClassId,
                
                Class = selectedClass, // Привязка объекта класса
                IsDeleted = true
            };

            App.Db.Students.Add(newStudent);
            App.Db.SaveChanges();

            // Обновляем DataGrid
            StudentDataGrid.ItemsSource = null;
            StudentDataGrid.ItemsSource = App.Db.Students.Local.ToBindingList();
        }

        

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedSt == null) return;

            if (MessageBox.Show("Вы уверены?", "Удалить запись?", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;


            selectedSt.IsDeleted = false;

            // Сохраняем изменения в базе данных
            App.Db.SaveChanges();

            // Обновляем DataGrid
            StudentDataGrid.ItemsSource = null;
            StudentDataGrid.ItemsSource = App.Db.Students.Local.ToBindingList();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedSt != null)
            {
                selectedSt.Surname = SurnameTextBox.Text;
                selectedSt.Name = NameTextBox.Text;
                selectedSt.Patronymic = PatronymicTextBox.Text;
                selectedSt.Birthday = BirthdayPicker.Text;
                selectedSt.IsDeleted = true;



                if (ClassComboBox.SelectedItem != null)
                {
                    var selectedClass = (Classes)ClassComboBox.SelectedItem;
                    selectedSt.IdClass = selectedClass.ClassId;
                    selectedSt.Class = selectedClass; // Привязываем объект класса
                }

                

                // Сохраняем изменения
                App.Db.SaveChanges();

                // Обновляем DataGrid
                StudentDataGrid.ItemsSource = null;
                StudentDataGrid.ItemsSource = App.Db.Students.Local.ToBindingList();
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
            StudentDataGrid.ItemsSource = null;
            StudentDataGrid.ItemsSource = App.Db.Students.Where(Filter).ToList();
        }

        private bool Filter(Students p)
        {
            if (p == null) return false;

            return !((!string.IsNullOrWhiteSpace(SearchTextBox.Text) && p.Surname != null && !p.Surname.Trim().Contains((SearchTextBox.Text.Trim()))));

        }
    }
}
