using ScheduleStudent.Core;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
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
    /// Логика взаимодействия для Class.xaml
    /// </summary>
    public partial class ClassWindow : Window
    {
        public ClassWindow()
        {
            InitializeComponent();
            Classes classes  = new Classes();
            ClassDataGrid.ItemsSource = App.Db.Classes.ToList();
            ClassDataGrid.DataContext = classes;
            stackSlass = new StackPanel();

            Loaded += OnLoaded;
        }
        Classes selectedSc = null;

        private void ClassDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.RemovedItems.Count > 0) return;

            selectedSc = (Classes)ClassDataGrid.SelectedItem;
            if (selectedSc == null) return;

            TitleTextBox.Text = selectedSc.ClassTitle;
            NumberTextBox.Text = selectedSc.Number;
           

            App.Db.Classes.AddOrUpdate(selectedSc);
            App.Db.SaveChanges();
            ClassDataGrid.ItemsSource = App.Db.Classes.ToList();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var newClasses = new Classes
            {
                ClassTitle = TitleTextBox.Text,
                Number = NumberTextBox.Text,
                IsDeleted = true,

            };

            App.Db.Classes.AddOrUpdate(newClasses);
            App.Db.SaveChanges();


            // Обновляем DataGrid
            ClassDataGrid.ItemsSource = null;
            ClassDataGrid.ItemsSource = App.Db.Classes.Local.ToBindingList();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedSc == null) return;

            if (MessageBox.Show("Вы уверены?", "Удалить запись?", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            
            selectedSc.IsDeleted = false;

            // Сохраняем изменения в базе данных
            App.Db.SaveChanges();

            // Обновляем DataGrid
            ClassDataGrid.ItemsSource = null;
            ClassDataGrid.ItemsSource = App.Db.Classes.Local.ToBindingList();
        }


        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedSc != null)
            {
                selectedSc.ClassTitle = TitleTextBox.Text;
                selectedSc.Number = NumberTextBox.Text;
                selectedSc.IsDeleted = true;


                App.Db.Classes.AddOrUpdate(selectedSc);
                App.Db.SaveChanges();
                ClassDataGrid.SelectedItem = selectedSc;

                ClassDataGrid.ItemsSource = null;
                ClassDataGrid.ItemsSource = App.Db.Classes.Local.ToBindingList();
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
            ClassDataGrid.ItemsSource = null;
            ClassDataGrid.ItemsSource = App.Db.Classes.Where(Filter).ToList();
        }


        private bool Filter(Classes p)
        {
            if (p == null) return false;



            return !((!string.IsNullOrWhiteSpace(SearchTextBox.Text) && p.Number != null && !p.Number.Trim().Contains((SearchTextBox.Text.Trim()))));
                     
        }
    }
    }

