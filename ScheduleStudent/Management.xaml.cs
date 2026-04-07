using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для Management.xaml
    /// </summary>
    public partial class Management : Window
    {
        public Management()
        {
            InitializeComponent();
        }

        private void UsersButton_Click(object sender, RoutedEventArgs e)
        {
            JournalWindow journalWindow = new JournalWindow();
            journalWindow.Show();
        }

        private void TeachersButton_Click(object sender, RoutedEventArgs e)
        {
              DocumentWindow documentWindow = new DocumentWindow();
              documentWindow.Show();
        }

        private void StudentsButton_Click(object sender, RoutedEventArgs e)
        {
             StudentDiary studentDiary = new StudentDiary();
            studentDiary.Show();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Сredentials authWindow = new Сredentials();
            authWindow.Show();

            // Закрываем текущее окно
            this.Close();
        }
    }
}
