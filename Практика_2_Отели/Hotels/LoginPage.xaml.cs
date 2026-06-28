using System.Windows;
using System.Windows.Controls;

namespace Hotels
{
    // Страница входа. Пускаем дальше только если логин/пароль верны.
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        // Кнопка "Войти"
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            // Ищем пользователя в базе через Core
            var user = Core.Login(LoginBox.Text, PasswordBox.Password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            // Запоминаем, кто вошёл, и переходим к списку отелей
            MainWindow.CurrentUser = user;
            NavigationService.Navigate(new HotelsPage());
        }

        // Кнопка "Регистрация" — переход на страницу регистрации
        private void GoRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
    }
}
