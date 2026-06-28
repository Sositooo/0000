using System.Windows;

namespace CarBuilder
{
    // Главное окно = рамка (Frame) + кнопки навигации.
    // Сами экраны — это страницы (Page), они грузятся в MainFrame.
    // Сначала показываем вход; панель навигации появляется после входа.
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // При старте показываем страницу входа
            MainFrame.Navigate(new LoginPage());
        }

        // Вызывается из LoginPage/RegisterPage после успешного входа:
        // показываем кнопки навигации и открываем страницу сборки.
        public void ShowMainMenu()
        {
            NavPanel.Visibility = Visibility.Visible;
            MainFrame.Navigate(new BuildPage());
        }

        // Переход на страницу сборки авто
        private void GoBuild_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new BuildPage());
        }

        // Переход на страницу всех сборок
        private void GoBuilds_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new BuildsPage());
        }

        // Выход: забываем пользователя, прячем меню, возвращаем экран входа
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            NavPanel.Visibility = Visibility.Collapsed;
            MainFrame.Navigate(new LoginPage());
        }
    }
}
