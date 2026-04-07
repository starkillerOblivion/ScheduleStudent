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

namespace ScheduleStudent
{
    /// <summary>
    /// Логика взаимодействия для SubjectsWindow.xaml
    /// </summary>
    public partial class SubjectsWindow : Window
    {
        public SubjectsWindow()
        {
            InitializeComponent();
            Subjects subjects = new Subjects();
            SubjectDataGrid.ItemsSource = App.Db.Subjects.ToList();
            SubjectDataGrid.DataContext = subjects;
            stackSubjects = new StackPanel();

            Loaded += OnLoaded;
        }

        Subjects selectedSb = null;

        private void SubjectDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.RemovedItems.Count > 0) return;

            selectedSb = (Subjects)SubjectDataGrid.SelectedItem;
            if (selectedSb == null) return;

            TitleTextBox.Text = selectedSb.SubTitle;
            DescriptionTextBox.Text = selectedSb.Description;


            App.Db.Subjects.AddOrUpdate(selectedSb);
            App.Db.SaveChanges();
            SubjectDataGrid.ItemsSource = App.Db.Subjects.ToList();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var newSubject = new Subjects
            {
                SubTitle = TitleTextBox.Text,
                Description = DescriptionTextBox.Text,
                IsDeleted = true,

            };

            App.Db.Subjects.AddOrUpdate(newSubject);
            App.Db.SaveChanges();


            // Обновляем DataGrid
            SubjectDataGrid.ItemsSource = null;
            SubjectDataGrid.ItemsSource = App.Db.Subjects.Local.ToBindingList();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedSb == null) return;

            if (MessageBox.Show("Вы уверены?", "Удалить запись?", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            
            selectedSb.IsDeleted = false;

            // Сохраняем изменения в базе данных
            App.Db.SaveChanges();

            // Обновляем DataGrid
            SubjectDataGrid.ItemsSource = null;
            SubjectDataGrid.ItemsSource = App.Db.Subjects.Local.ToBindingList();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedSb != null)
            {
                selectedSb.SubTitle = TitleTextBox.Text;
                selectedSb.Description = DescriptionTextBox.Text;
                selectedSb.IsDeleted = true;


                App.Db.Subjects.AddOrUpdate(selectedSb);
                App.Db.SaveChanges();
                SubjectDataGrid.SelectedItem = selectedSb;

                SubjectDataGrid.ItemsSource = null;
                SubjectDataGrid.ItemsSource = App.Db.Subjects.Local.ToBindingList();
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
            SubjectDataGrid.ItemsSource = null;
            SubjectDataGrid.ItemsSource = App.Db.Subjects.Where(Filter).ToList();
        }

        private bool Filter(Subjects p)
        {
            if (p == null) return false;

            return !((!string.IsNullOrWhiteSpace(SearchTextBox.Text) && p.SubTitle != null && !p.SubTitle.Trim().Contains((SearchTextBox.Text.Trim()))));

        }
    }
}
