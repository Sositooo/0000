using System.Windows.Controls;

namespace Conferences
{
    // Страница просмотра: сверху профили пользователей, снизу инфо о конференциях.
    // Две таблицы на одной странице — только чтение, из базы через Core.
    public partial class ProfilesPage : Page
    {
        public ProfilesPage()
        {
            InitializeComponent();
            // Заполняем обе таблицы данными из базы
            UsersList.ItemsSource = Core.GetUsers();
            ConferencesInfoList.ItemsSource = Core.GetAllConferences();
        }
    }
}
