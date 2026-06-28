using System.Windows;
using System.Windows.Controls;

namespace CarBuilder
{
    // Страница входа: логин + пароль. Проверка через Core.Login.
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        // Кнопка "Войти"
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            // Core сам проверит данные и вернёт текст ошибки или null
            string error = Core.Login(LoginBox.Text, PasswordBox.Password);
            if (error != null) { MessageBox.Show(error); return; }

            // Вход успешен — показываем главное меню (метод в MainWindow)
            var main = (MainWindow)Window.GetWindow(this);
            main.ShowMainMenu();
        }

        // Кнопка "Регистрация" — переходим на страницу регистрации
        private void Register_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
    }
}
