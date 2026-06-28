using System.Windows;
using System.Windows.Controls;

namespace Conferences
{
    // Страница регистрации на конференцию.
    // Главная фишка: вводишь логин -> ФИО и Email подставляются из базы (автозаполнение).
    public partial class RegisterPage : Page
    {
        private Conference _conference;   // на какую конференцию регистрируемся
        private int? _userId;             // id пользователя из базы (если логин нашёлся), иначе null

        public RegisterPage(Conference conference)
        {
            InitializeComponent();
            _conference = conference;

            // Показываем выбранную конференцию (название + дата)
            ConferenceText.Text = _conference.Title + "  (" + _conference.Date.ToShortDateString() + ")";
        }

        // Кнопка "Подставить" — заполнить ФИО/email по логину
        private void Fill_Click(object sender, RoutedEventArgs e) => FillByLogin();

        // Ушли из поля логина — тоже пробуем подставить (удобно, можно не жать кнопку)
        private void LoginBox_LostFocus(object sender, RoutedEventArgs e) => FillByLogin();

        // Сама подстановка: ищем пользователя по логину и заполняем поля
        private void FillByLogin()
        {
            var user = Core.GetUserByLogin(LoginBox.Text);
            if (user == null)
            {
                // Логина нет в базе — это не ошибка, можно ввести ФИО/email руками
                _userId = null;
                return;
            }

            // Нашли — подставляем данные из профиля и запоминаем id
            _userId = user.Id;
            FullNameBox.Text = user.FullName;
            EmailBox.Text = user.Email;
        }

        // Кнопка "Зарегистрироваться"
        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            // Core сам проверит ФИО/email и вернёт текст ошибки или null
            string error = Core.Register(_conference.Id, _userId, FullNameBox.Text, EmailBox.Text);

            if (error != null) { MessageBox.Show(error); return; }

            MessageBox.Show("Вы зарегистрированы на: " + _conference.Title);
            NavigationService.GoBack();   // возвращаемся назад
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack) NavigationService.GoBack();
        }
    }
}
