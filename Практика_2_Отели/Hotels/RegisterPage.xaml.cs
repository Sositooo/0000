using System.Windows;
using System.Windows.Controls;

namespace Hotels
{
    // Страница регистрации. Создаёт нового пользователя в БД.
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        // Кнопка "Зарегистрироваться"
        private void Register_Click(object sender, RoutedEventArgs e)
        {
            // Core.Register вернёт текст ошибки или null при успехе
            string error = Core.Register(LoginBox.Text, PasswordBox.Password);
            if (error != null)
            {
                MessageBox.Show(error);
                return;
            }

            MessageBox.Show("Регистрация прошла успешно, теперь войдите");
            NavigationService.Navigate(new LoginPage());
        }

        // Кнопка "Назад ко входу"
        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}
