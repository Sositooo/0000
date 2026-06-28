using System;
using System.Windows;
using System.Windows.Controls;

namespace Conferences
{
    // Страница с календарём: выбираешь дату — внизу список конференций в этот день.
    // По умолчанию календарь стоит на СЕГОДНЯ.
    public partial class ConferencesPage : Page
    {
        public ConferencesPage()
        {
            InitializeComponent();
            DateCalendar.SelectedDate = DateTime.Today;   // по умолчанию сегодня
            LoadConferences(DateTime.Today);
        }

        // При смене даты в календаре — перезагружаем список конференций
        private void Date_Changed(object sender, SelectionChangedEventArgs e)
        {
            var date = DateCalendar.SelectedDate ?? DateTime.Today;
            LoadConferences(date);
        }

        // Загружаем конференции на выбранный день (через Core)
        private void LoadConferences(DateTime date)
        {
            // список ещё может быть не создан при первом вызове из конструктора
            if (ConferencesList == null) return;

            DateHeader.Text = "Конференции на " + date.ToShortDateString();
            ConferencesList.ItemsSource = Core.GetConferencesByDate(date);
        }

        // Кнопка "Зарегистрироваться" в строке: открываем страницу регистрации
        private void Register_Click(object sender, RoutedEventArgs e)
        {
            // Достаём конференцию, которую положили в Tag кнопки
            var conference = (Conference)((Button)sender).Tag;
            // Переходим на страницу регистрации и передаём ей конференцию
            NavigationService.Navigate(new RegisterPage(conference));
        }
    }
}
