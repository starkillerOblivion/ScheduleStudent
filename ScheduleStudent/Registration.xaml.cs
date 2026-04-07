
using ScheduleStudent.Core;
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
    /// Логика взаимодействия для Registration.xaml
    /// </summary>
    public partial class Registration : Window
    {
        MyContext db;

        public Registration()
        {
            InitializeComponent();
            db = new MyContext();
            RoleComboBox.ItemsSource = App.Db.Roles.ToList();
        }



        private void RegButton_Click(object sender, RoutedEventArgs e)
        {
            string surname = textBoxSurname.Text.Trim();
            string name = textBoxName.Text.Trim();
            string patronymic = textBoxPatronymic.Text.Trim();
            string login = textBoxLogin.Text.Trim();
            string pass = textBoxPass.Password.Trim();
            string pass2 = textBoxPass2.Password.Trim();

            if (login.Length < 5)
            {
                textBoxLogin.ToolTip = "Логин должен содержать минимум 5 символов";
                textBoxLogin.Background = Brushes.Beige;
                return;
            }
            if (pass.Length < 5)
            {
                textBoxPass.ToolTip = "Пароль должен содержать минимум 5 символов";
                textBoxPass.Background = Brushes.Beige;
                return;
            }
            if (pass != pass2)
            {
                textBoxPass2.ToolTip = "Пароли не совпадают";
                textBoxPass2.Background = Brushes.Beige;
                return;
            }

            using (MyContext db = new MyContext())
            {
                var selectedRole = (Roles)RoleComboBox.SelectedItem;
                if (selectedRole == null)
                {
                    MessageBox.Show("Выберите роль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Users newUser = new Users
                {
                    Surname = surname,
                    Name = name,
                    Patronymic = patronymic,
                    Login = login,
                    Password = pass,
                    IdRole = selectedRole.RoleId,
                    IsDeleted = true
                };

                db.Users.Add(newUser);
                db.SaveChanges();
            }

            MessageBox.Show("Регистрация прошла успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            // Открываем окно авторизации
            Сredentials authWindow = new Сredentials();
            authWindow.Show();

            // Закрываем текущее окно (Registration)
            this.Close();
        }

        private void ExButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
           mainWindow.Show();
            this.Close();
        }
    }
}



