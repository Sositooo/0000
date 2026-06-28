using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Canteen
{
    // Страница оформления: выбрать свободное место, способ оплаты,
    // при наличных — ввести внесённую сумму и увидеть сдачу.
    public partial class CheckoutPage : Page
    {
        private decimal _total;   // стоимость подноса (берём из CurrentTray)

        public CheckoutPage()
        {
            InitializeComponent();

            _total = CurrentTray.GetTotal();

            ShowTray();                              // показать состав и сумму подноса
            SeatCombo.ItemsSource = Core.GetFreeSeats();   // только свободные места
            if (SeatCombo.Items.Count > 0) SeatCombo.SelectedIndex = 0;

            UpdateChange();                          // посчитать сдачу (пока 0)
        }

        // Показать список выбранных блюд и итоговую сумму
        private void ShowTray()
        {
            var sb = new StringBuilder();
            if (CurrentTray.Soup  != null) sb.AppendLine("Суп: "     + CurrentTray.Soup.Name);
            if (CurrentTray.Main  != null) sb.AppendLine("Второе: "  + CurrentTray.Main.Name);
            if (CurrentTray.Salad != null) sb.AppendLine("Салат: "   + CurrentTray.Salad.Name);
            if (CurrentTray.Drink != null) sb.AppendLine("Напиток: " + CurrentTray.Drink.Name);

            TrayText.Text  = sb.ToString().TrimEnd();
            TotalText.Text = "Итого к оплате: " + _total;
        }

        // Переключили способ оплаты: блок "Внесено/Сдача" нужен только для наличных
        private void Payment_Changed(object sender, RoutedEventArgs e)
        {
            // CashPanel может быть ещё не создан при первом Checked из XAML
            if (CashPanel == null) return;
            CashPanel.Visibility = (CashRadio.IsChecked == true)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // Ввели сумму "Внесено" — пересчитать сдачу
        private void PaidBox_Changed(object sender, TextChangedEventArgs e)
        {
            UpdateChange();
        }

        // Сдача = внесено − стоимость. Если ещё не ввели число — показываем 0.
        private void UpdateChange()
        {
            if (ChangeText == null) return;

            decimal paid;
            if (decimal.TryParse(PaidBox.Text, out paid))
                ChangeText.Text = "Сдача: " + (paid - _total);
            else
                ChangeText.Text = "Сдача: 0";
        }

        // Кнопка "Оформить"
        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            var seat = SeatCombo.SelectedItem as Seat;
            if (seat == null) { MessageBox.Show("Нет свободных мест или место не выбрано"); return; }

            // Способ оплаты строкой — как хранится в базе
            string payment = (CashRadio.IsChecked == true) ? "Наличные" : "Карта";

            // Если платят наличными — проверяем внесённую сумму и считаем сдачу
            if (CashRadio.IsChecked == true)
            {
                decimal paid;
                if (!decimal.TryParse(PaidBox.Text, out paid))
                {
                    MessageBox.Show("Введите внесённую сумму числом");
                    return;
                }
                if (paid < _total)
                {
                    MessageBox.Show("Внесённой суммы не хватает на оплату подноса");
                    return;
                }
            }

            // Создаём заказ: Core добавит заказ и пометит место занятым
            string error = Core.CreateOrder(seat.Id, _total, payment);
            if (error != null) { MessageBox.Show(error); return; }

            // Сообщение об успехе (для наличных дополнительно показываем сдачу)
            string done = "Заказ оформлен! Место №" + seat.Number;
            if (payment == "Наличные")
            {
                decimal paid = decimal.Parse(PaidBox.Text);
                done += ", сдача: " + (paid - _total);
            }
            MessageBox.Show(done);

            CurrentTray.Clear();             // поднос съеден — очищаем
            NavigationService.Navigate(new MenuPage());   // возвращаемся в меню
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack) NavigationService.GoBack();
        }
    }
}
