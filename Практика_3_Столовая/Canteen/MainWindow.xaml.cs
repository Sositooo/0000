using System.Windows;

namespace Canteen
{
    // Главное окно = рамка (Frame) + кнопки навигации.
    // Сами экраны — это страницы (Page), они грузятся в MainFrame.
    // CheckoutPage открывается со страницы подноса (TrayPage), не из меню —
    // сначала нужно собрать поднос.
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // При старте показываем меню
            MainFrame.Navigate(new MenuPage());
        }

        // Переход на страницу меню (блюда + комбо)
        private void GoMenu_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MenuPage());
        }

        // Переход на страницу сборки подноса
        private void GoTray_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new TrayPage());
        }
    }
}
