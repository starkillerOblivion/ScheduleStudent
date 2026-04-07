

using ScheduleStudent;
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
    /// Логика взаимодействия для Сredentials.xaml
    /// </summary>
    public partial class Сredentials : Window
    {
        public Сredentials()
        {
            InitializeComponent();
            
        }

        private void CredButton_Click(object sender, RoutedEventArgs e)
        {
            
            //Registration registration = new Registration();
            //registration.Show();
        }

        private void AutButton_Click(object sender, RoutedEventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            string pass = textBoxPass.Password.Trim();

            if (login.Length < 3)
            {
                textBoxLogin.ToolTip = "Логин должен содержать минимум 3 символа";
                textBoxLogin.Background = Brushes.Beige;
                return;
            }
            if (pass.Length < 3)
            {
                textBoxPass.ToolTip = "Пароль должен содержать минимум 3 символа";
                textBoxPass.Background = Brushes.Beige;
                return;
            }

            using (var db = new MyContext())
            {
                var AutUser = db.Users.Include(u => u.Role).FirstOrDefault(u => u.Login == login && u.Password == pass);

                if (AutUser != null)
                {
                    MessageBox.Show($"Добро пожаловать, {AutUser.Name}! Ваша роль: {AutUser.Role.Title}");

                    // Открываем соответствующее окно в зависимости от роли
                    switch (AutUser.Role.Title)
                    {
                        case "Admin":
                            var result = MessageBox.Show(
                                "Вы администратор. Хотите зарегистрировать нового пользователя?",
                                "Регистрация нового пользователя",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Question);

                            if (result == MessageBoxResult.Yes)
                            {
                                var registrationWindow = new Registration();
                                registrationWindow.Show();
                            }
                            else
                            {
                                var mainWindow = new MainWindow();
                                mainWindow.Show();
                            }
                            break;

                        case "Manager":
                            var management = new Management();
                            management.Show();
                            
                            break;

                        case "Student":
                            var studentDiary = new StudentDiary();
                            studentDiary.Show();
                            break;

                        default:
                            MessageBox.Show("Роль не распознана. Доступ ограничен.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                    }

                    Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }


        private void textBoxPass_PasswordChanged(object sender, TextChangedEventArgs e)
        {


            Button2.IsEnabled = !string.IsNullOrEmpty(textBoxPass.Password);


        }

        private void textBoxLogin_TextChanged_1(object sender, TextChangedEventArgs e)
        {
            Button2.IsEnabled = !string.IsNullOrEmpty(textBoxLogin.Text) || !string.IsNullOrEmpty(textBoxPass.Password);
        }

    }
}
