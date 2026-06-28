using System.Windows.Controls;

namespace CarBuilder
{
    // Страница со списком ВСЕХ сборок (своих и чужих).
    // Для каждой показываем автора, состав и характеристики.
    public partial class BuildsPage : Page
    {
        public BuildsPage()
        {
            InitializeComponent();
            LoadData();
        }

        // Загружаем все сборки из базы (через Core) в таблицу.
        // Core уже собрал готовые строки (автор + компоненты + суммы).
        private void LoadData()
        {
            BuildsList.ItemsSource = Core.GetAllBuilds();
        }
    }
}
