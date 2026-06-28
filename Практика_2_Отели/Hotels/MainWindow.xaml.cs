using System.Windows;

namespace Hotels
{
    // Главное окно = просто рамка (Frame) под страницы.
    // В игру пускаем только после входа, поэтому стартуем с LoginPage.
    public partial class MainWindow : Window
    {
        // Кто сейчас вошёл. Заполняется на LoginPage/RegisterPage,
        // читается на HotelPage (чтобы знать автора отзыва).
        // Простой способ "поделиться" пользователем между страницами без MVVM.
        public static User CurrentUser;

        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
        }
    }
}
