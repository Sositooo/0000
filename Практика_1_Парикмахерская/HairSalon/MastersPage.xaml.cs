using System.Windows;
using System.Windows.Controls;

namespace HairSalon
{
    // Страница со списком мастеров. Можно записаться к мастеру без выбора причёски.
    public partial class MastersPage : Page
    {
        public MastersPage()
        {
            InitializeComponent();
            MastersList.ItemsSource = Core.GetMasters();   // грузим мастеров из базы
        }

        // Записаться к мастеру без причёски: открываем страницу записи,
        // передаём выбранного мастера, причёска = null.
        private void Book_Click(object sender, RoutedEventArgs e)
        {
            var master = (Master)((Button)sender).Tag;
            NavigationService.Navigate(new BookingPage(null, master));
        }
    }
}
