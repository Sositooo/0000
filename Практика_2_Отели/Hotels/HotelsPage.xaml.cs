using System.Windows;
using System.Windows.Controls;

namespace Hotels
{
    // Страница со списком отелей + поиск по названию.
    public partial class HotelsPage : Page
    {
        public HotelsPage()
        {
            InitializeComponent();
            LoadData();
        }

        // Загружаем отели из базы. search = что ввели в строку поиска (или пусто).
        private void LoadData()
        {
            HotelsList.ItemsSource = Core.GetHotels(SearchBox.Text);
        }

        // Поиск по мере ввода: на каждое изменение текста — перезагружаем список
        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadData();
        }

        // Кнопка "Найти" (на случай если удобнее жать кнопку) — то же самое
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        // Кнопка "Открыть" в строке: переходим на страницу выбранного отеля
        private void Open_Click(object sender, RoutedEventArgs e)
        {
            var hotel = (Hotel)((Button)sender).Tag;
            NavigationService.Navigate(new HotelPage(hotel));
        }
    }
}
