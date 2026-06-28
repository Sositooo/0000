using System.Windows.Controls;

namespace Canteen
{
    // Страница меню: список всех блюд (с типом) и список готовых комбо.
    public partial class MenuPage : Page
    {
        public MenuPage()
        {
            InitializeComponent();
            LoadData();
        }

        // Загружаем блюда и комбо из базы (через Core) в два списка
        private void LoadData()
        {
            DishesList.ItemsSource = Core.GetDishes();
            CombosList.ItemsSource = Core.GetCombos();
        }
    }
}
