using ScheduleStudent.Core;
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
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ScheduleStudent
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void UsersButton_Click(object sender, RoutedEventArgs e)
        {
           ClassWindow classWindow = new ClassWindow();
            classWindow.Show();
        }

        private void TeachersButton_Click(object sender, RoutedEventArgs e)
        {
            TeacherWindow teacherWindow = new TeacherWindow();
            teacherWindow.Show();
        }

        private void StudentsButton_Click(object sender, RoutedEventArgs e)
        {
             StudentWindow studentWindow = new StudentWindow();
            studentWindow.Show();
        }

        private void SubjectsButton_Click(object sender, RoutedEventArgs e)
        {
              SubjectsWindow subjectsWindow = new SubjectsWindow();
              subjectsWindow.Show();
        }

        private void ScheduleButton_Click(object sender, RoutedEventArgs e)
        {
               ScheduleWindow scheduleWindow = new ScheduleWindow();
            scheduleWindow.Show();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Вы хотите выйти из программы?",
                "Подтверждение выхода",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Close(); // Закрываем приложение
            }
        }


        private void DocButton_Click(object sender, RoutedEventArgs e)
        {
            DocumentWindow documentWindow = new DocumentWindow();
            documentWindow.Show();
        }

        private void JourButton_Click(object sender, RoutedEventArgs e)
        {
            JournalWindow journalWindow = new JournalWindow();
            journalWindow.Show();
        }
    }
}
