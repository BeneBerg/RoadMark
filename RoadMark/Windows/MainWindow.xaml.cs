using RoadMark.Pages;
using RoadMark.Windows;
using System.Windows;
using System.Windows.Controls;

namespace RoadMark.Windows
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new DashboardPage());
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            string pageName = button.Tag.ToString();

            switch (pageName)
            {
                case "Dashboard":
                    MainFrame.Navigate(new DashboardPage());
                    break;

                case "Specialists":
                    MainFrame.Navigate(new SpecialistsPage());
                    break;

                case "RoadObjects":
                    MainFrame.Navigate(new RoadObjectsPage());
                    break;

                case "WorkTasks":
                    MainFrame.Navigate(new WorkTasksPage());
                    break;

                case "Reports":
                    MainFrame.Navigate(new ReportsPage());
                    break;

                case "References":
                    MainFrame.Navigate(new ReferencesPage());
                    break;
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            this.Close();
        }
    }
}
