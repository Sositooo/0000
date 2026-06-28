using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace HairSalon
{
    // Страница записи: выбираем мастера, день (календарь), свободное время.
    // Причёска может быть задана (пришли со страницы причёсок) или нет.
    public partial class BookingPage : Page
    {
        private Hairstyle _hairstyle;   // выбранная причёска (или null)

        // Все возможные часы работы салона
        private readonly string[] _allTimes =
            { "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00", "17:00" };

        // Конструктор 1: пришли со страницы причёсок (причёска есть, мастера выберем тут)
        public BookingPage(Hairstyle hairstyle) : this(hairstyle, null) { }

        // Конструктор 2: пришли со страницы мастеров (мастер есть, причёски нет)
        public BookingPage(Hairstyle hairstyle, Master master)
        {
            InitializeComponent();
            _hairstyle = hairstyle;

            // Показываем причёску (или "без причёски")
            HairstyleText.Text = _hairstyle != null
                ? _hairstyle.Name + "  (" + _hairstyle.Price + ")"
                : "без причёски";

            // Заполняем выпадающий список мастеров
            MasterCombo.ItemsSource = Core.GetMasters();
            if (master != null)
            {
                // Если мастер уже известен — выбираем его
                MasterCombo.SelectedItem = MasterCombo.Items
                    .Cast<Master>().FirstOrDefault(m => m.Id == master.Id);
            }

            DateCalendar.SelectedDate = DateTime.Today;   // по умолчанию сегодня
            RefreshTimes();
        }

        // При смене мастера — пересчитать свободное время
        private void MasterCombo_Changed(object sender, SelectionChangedEventArgs e) => RefreshTimes();

        // При смене дня — пересчитать свободное время
        private void Date_Changed(object sender, SelectionChangedEventArgs e) => RefreshTimes();

        // Пересобрать список свободных часов = все часы минус занятые
        private void RefreshTimes()
        {
            // Список ещё может быть не создан при первом вызове из конструктора
            if (TimeCombo == null) return;

            var master = MasterCombo.SelectedItem as Master;
            var date = DateCalendar.SelectedDate ?? DateTime.Today;

            List<string> busy = master != null
                ? Core.GetBusyTimes(master.Id, date)   // занятые часы из базы
                : new List<string>();

            // Оставляем только свободные часы
            TimeCombo.ItemsSource = _allTimes.Where(t => !busy.Contains(t)).ToList();
            if (TimeCombo.Items.Count > 0) TimeCombo.SelectedIndex = 0;
        }

        // Кнопка "Записаться"
        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            var master = MasterCombo.SelectedItem as Master;
            if (master == null) { MessageBox.Show("Выберите мастера"); return; }

            var date = DateCalendar.SelectedDate ?? DateTime.Today;
            var time = TimeCombo.SelectedItem as string;

            // Core сам проверит имя/время/занятость и вернёт текст ошибки или null
            string error = Core.CreateAppointment(
                master.Id, _hairstyle?.Id, ClientNameBox.Text, date, time);

            if (error != null) { MessageBox.Show(error); return; }

            MessageBox.Show("Вы записаны! " + date.ToShortDateString() + " в " + time);
            NavigationService.GoBack();   // возвращаемся назад
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack) NavigationService.GoBack();
        }
    }
}
