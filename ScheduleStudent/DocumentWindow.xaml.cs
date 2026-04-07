using ScheduleStudent.Core;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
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
    /// Логика взаимодействия для DocumentWindow.xaml
    /// </summary>
    public partial class DocumentWindow : Window
    {
        public DocumentWindow()
        {
            InitializeComponent();
            Documents documents = new Documents();
            DocumentDataGrid.ItemsSource = App.Db.Documents.ToList();
            DocumentDataGrid.DataContext = documents;
            stackDoc = new StackPanel();

            ClassComboBox.ItemsSource = App.Db.Classes.Where(c => c.IsDeleted == true).ToList();
            SubjectComboBox.ItemsSource = App.Db.Subjects.Where(s => s.IsDeleted == true).ToList();

            Loaded += OnLoaded;

        }

        Documents selectedDc = null;
        private void DocumentDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DocumentDataGrid.SelectedItem == null) return;

            selectedDc = (Documents)DocumentDataGrid.SelectedItem;

            // Заполняем поля формы
            TitleTextBox.Text = selectedDc.Title;
            DescriptionTextBox.Text = selectedDc.Description;

            // Устанавливаем выбранные элементы в ComboBox
            SubjectComboBox.SelectedItem = App.Db.Subjects.FirstOrDefault(s => s.SubjectId == selectedDc.IdSubject);
            ClassComboBox.SelectedItem = App.Db.Classes.FirstOrDefault(c => c.ClassId == selectedDc.IdClass);
        }


        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectComboBox.SelectedItem == null || ClassComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите предмет и класс!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedSubject = (Subjects)SubjectComboBox.SelectedItem;
            var selectedClass = (Classes)ClassComboBox.SelectedItem;

            var newDocument = new Documents
            {
                Title = TitleTextBox.Text,
                Description = DescriptionTextBox.Text,
                IdSubject = selectedSubject.SubjectId,
                IdClass = selectedClass.ClassId,
                Subject = selectedSubject, // Привязка объекта предмета
                Classes = selectedClass, // Привязка объекта класса
                IsDeleted = true
            };

            App.Db.Documents.Add(newDocument);
            App.Db.SaveChanges();

            // Обновляем DataGrid
            DocumentDataGrid.ItemsSource = null;
            DocumentDataGrid.ItemsSource = App.Db.Documents.Local.ToBindingList();
        }


        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedDc == null) return;

            if (MessageBox.Show("Вы уверены?", "Удалить запись?", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;


            selectedDc.IsDeleted = false;

            // Сохраняем изменения в базе данных
            App.Db.SaveChanges();

            // Обновляем DataGrid
            DocumentDataGrid.ItemsSource = null;
            DocumentDataGrid.ItemsSource = App.Db.Documents.Local.ToBindingList();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedDc != null)
            {
                selectedDc.Title = TitleTextBox.Text;
                selectedDc.Description = DescriptionTextBox.Text;
                selectedDc.IsDeleted = true;


                // Обновляем связь с предметом
                if (SubjectComboBox.SelectedItem != null)
                {
                    var selectedSubject = (Subjects)SubjectComboBox.SelectedItem;
                    selectedDc.IdSubject = selectedSubject.SubjectId;
                    selectedDc.Subject = selectedSubject; // Привязываем объект предмета
                }

                // Обновляем связь с классом
                if (ClassComboBox.SelectedItem != null)
                {
                    var selectedClass = (Classes)ClassComboBox.SelectedItem;
                    selectedDc.IdClass = selectedClass.ClassId;
                    selectedDc.Classes = selectedClass; // Привязываем объект класса
                }

                // Сохраняем изменения
                App.Db.SaveChanges();

                // Обновляем DataGrid
                DocumentDataGrid.ItemsSource = null;
                DocumentDataGrid.ItemsSource = App.Db.Documents.Local.ToBindingList();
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
            DocumentDataGrid.ItemsSource = null;
            DocumentDataGrid.ItemsSource = App.Db.Documents.Where(Filter).ToList();
        }


        private bool Filter(Documents p)
        {
            if (p == null) return false;



            return !((!string.IsNullOrWhiteSpace(SearchTextBox.Text) && p.SubjectTitle != null && !p.SubjectTitle.Trim().Contains((SearchTextBox.Text.Trim()))));

        }
    }
}
