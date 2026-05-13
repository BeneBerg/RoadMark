using RoadMark.Helpers;
using RoadMark.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace RoadMark.Windows
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Text = "";

            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            List<string> errors = ValidationHelper.ValidateLogin(login, password);

            if (errors.Any())
            {
                ErrorTextBlock.Text = string.Join("\n", errors);
                return;
            }

            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    var user = db.Users
                        .FirstOrDefault(u => u.Login == login && u.Password == password);

                    if (user == null)
                    {
                        ErrorTextBlock.Text = "Неверный логин или пароль.";
                        return;
                    }

                    MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorTextBlock.Text = "Ошибка подключения к базе данных.";
                MessageHelper.ShowError("Ошибка подключения к базе данных:\n" + ex.Message);
            }
        }
    }
}