using System.Windows;

namespace HairSalon
{
    // Главное окно = рамка (Frame) + кнопки навигации.
    // Сами экраны — это страницы (Page), они грузятся в MainFrame.
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // При старте показываем страницу причёсок
            MainFrame.Navigate(new HairstylesPage());
        }

        // Переход на страницу причёсок
        private void GoHairstyles_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new HairstylesPage());
        }

        // Переход на страницу мастеров
        private void GoMasters_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MastersPage());
        }
    }
}
