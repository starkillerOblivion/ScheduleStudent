using ScheduleStudent.Core;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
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
    /// Логика взаимодействия для StudentDiary.xaml
    /// </summary>
    public partial class StudentDiary : Window
    {
        public StudentDiary()
        {
            InitializeComponent();
             Schedules schedules = new Schedules();
            ClassComboBox.ItemsSource = App.Db.Classes.Where(s => s.IsDeleted == true).ToList();
            SubjectComboBox.ItemsSource = App.Db.Subjects.Where(s => s.IsDeleted == true).ToList();

        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new MyContext())
            {
                var schedules = db.Schedules
                    .Include(s => s.Class)
                    .Include(s => s.Subject)
                    .Where(s => s.IsDeleted) // Фильтруем только удаленные записи
                    .ToList();

                // Фильтр по дате
                if (ScheduleDatePicker.SelectedDate.HasValue)
                {
                    DateTime selectedDate = ScheduleDatePicker.SelectedDate.Value;
                    schedules = schedules.Where(s => DateTime.TryParse(s.Date, out DateTime scheduleDate) && scheduleDate.Date == selectedDate.Date).ToList();
                }

                // Фильтр по классу
                if (ClassComboBox.SelectedItem != null)
                {
                    var selectedClass = (Classes)ClassComboBox.SelectedItem;
                    schedules = schedules.Where(s => s.IdClass == selectedClass.ClassId).ToList();
                }

                // Фильтр по предмету
                if (SubjectComboBox.SelectedItem != null)
                {
                    var selectedSubject = (Subjects)SubjectComboBox.SelectedItem;
                    schedules = schedules.Where(s => s.IdSubject == selectedSubject.SubjectId).ToList();
                }

                // Проверяем, есть ли данные
                if (schedules.Any())
                {
                    ScheduleDataGrid.ItemsSource = schedules;
                }
                else
                {
                    MessageBox.Show("Записи отсутствуют", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    ScheduleDataGrid.ItemsSource = null; // Очищаем DataGrid
                }
            }

        }


        private void ClButton_Click(object sender, RoutedEventArgs e)
        {
             Сredentials credentials = new Сredentials();
            credentials.Show();
            // Закрываем текущее окно
            this.Close();
        }

        private void CleanButton_Click(object sender, RoutedEventArgs e)
        {
            ClassComboBox.SelectedItem = null;
            SubjectComboBox.SelectedItem = null;
            

            // Очистка DatePicker
            ScheduleDatePicker.SelectedDate = null;

            // Принудительное обновление привязки
            ClassComboBox.ItemsSource = null;
            ClassComboBox.ItemsSource = App.Db.Classes.ToList();

            SubjectComboBox.ItemsSource = null;
            SubjectComboBox.ItemsSource = App.Db.Subjects.ToList();

            
        }
    }
}
