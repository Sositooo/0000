using System.Windows;
using System.Windows.Controls;

namespace HairSalon
{
    // Страница со списком причёсок + сортировка по цене + кнопка "Записаться".
    public partial class HairstylesPage : Page
    {
        private bool _ascending = true;   // текущее направление сортировки

        public HairstylesPage()
        {
            InitializeComponent();
            LoadData();
        }

        // Загружаем причёски из базы (через Core) в список
        private void LoadData()
        {
            HairstylesList.ItemsSource = Core.GetHairstyles(_ascending);
        }

        // Кнопка сортировки: переключаем направление и перезагружаем
        private void Sort_Click(object sender, RoutedEventArgs e)
        {
            _ascending = !_ascending;
            LoadData();
        }

        // Кнопка "Записаться" в строке: открываем страницу записи с выбранной причёской
        private void Book_Click(object sender, RoutedEventArgs e)
        {
            // Достаём причёску, которую положили в Tag кнопки
            var hairstyle = (Hairstyle)((Button)sender).Tag;
            // Переходим на страницу записи и передаём ей причёску
            NavigationService.Navigate(new BookingPage(hairstyle));
        }
    }
}
