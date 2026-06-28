using System.Windows;

namespace Conferences
{
    // Главное окно = рамка (Frame) + кнопки навигации.
    // Сами экраны — это страницы (Page), они грузятся в MainFrame.
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // При старте показываем страницу конференций (с календарём)
            MainFrame.Navigate(new ConferencesPage());
        }

        // Переход на страницу конференций
        private void GoConferences_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ConferencesPage());
        }

        // Переход на страницу профилей и конференций
        private void GoProfiles_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProfilesPage());
        }
    }
}
