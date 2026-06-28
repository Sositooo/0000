using System.Windows;
using System.Windows.Controls;

namespace CarBuilder
{
    // Страница регистрации: создаём нового пользователя через Core.Register.
    // После успеха пользователь сразу считается вошедшим.
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        // Кнопка "Зарегистрироваться"
        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string error = Core.Register(LoginBox.Text, PasswordBox.Password);
            if (error != null) { MessageBox.Show(error); return; }

            // Регистрация успешна — сразу показываем главное меню
            var main = (MainWindow)Window.GetWindow(this);
            main.ShowMainMenu();
        }

        // Кнопка "Назад ко входу"
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack) NavigationService.GoBack();
            else NavigationService.Navigate(new LoginPage());
        }
    }
}
