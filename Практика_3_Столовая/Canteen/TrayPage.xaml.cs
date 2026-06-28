using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Canteen
{
    // Страница сборки подноса: 4 списка (Суп/Второе/Салат/Напиток).
    // В каждом первый пункт "(пропустить)" — значит этот тип не берём.
    //
    // Элемент списка — пара (текст для показа, само блюдо).
    // У пункта "(пропустить)" блюдо = null. Так список ровно показывает
    // и заглушку, и блюда с ценой (DisplayMemberPath="Key" в XAML).
    public partial class TrayPage : Page
    {
        public TrayPage()
        {
            InitializeComponent();
            FillCombos();
        }

        // Наполняем каждый список блюдами своего типа + пунктом "(пропустить)"
        private void FillCombos()
        {
            FillOne(SoupCombo,  "Суп");
            FillOne(MainCombo,  "Второе");
            FillOne(SaladCombo, "Салат");
            FillOne(DrinkCombo, "Напиток");
            UpdateTotal();
        }

        // Один список: сначала "(пропустить)" (блюдо null), потом блюда нужного типа.
        private void FillOne(ComboBox combo, string type)
        {
            var items = new List<KeyValuePair<string, Dish>>();
            items.Add(new KeyValuePair<string, Dish>("(пропустить)", null));
            foreach (var dish in Core.GetDishesByType(type))
                items.Add(new KeyValuePair<string, Dish>(dish.Name + " — " + dish.Price, dish));

            combo.ItemsSource = items;
            combo.SelectedIndex = 0;   // по умолчанию "(пропустить)"
        }

        // Достаём выбранное блюдо из списка. "(пропустить)" → null.
        private Dish GetSelected(ComboBox combo)
        {
            if (combo.SelectedItem == null) return null;
            return ((KeyValuePair<string, Dish>)combo.SelectedItem).Value;
        }

        // При любом изменении выбора — пересчитать сумму
        private void Any_Changed(object sender, SelectionChangedEventArgs e)
        {
            UpdateTotal();
        }

        // Сложить цены выбранных блюд и показать
        private void UpdateTotal()
        {
            if (TotalText == null) return;   // при первом вызове из конструктора список ещё не готов

            decimal total = 0;
            var soup  = GetSelected(SoupCombo);
            var main  = GetSelected(MainCombo);
            var salad = GetSelected(SaladCombo);
            var drink = GetSelected(DrinkCombo);

            if (soup  != null) total += soup.Price;
            if (main  != null) total += main.Price;
            if (salad != null) total += salad.Price;
            if (drink != null) total += drink.Price;

            TotalText.Text = "Итого: " + total;
        }

        // Кнопка "Перейти к оплате": сохраняем выбор в CurrentTray и идём на оплату
        private void ToCheckout_Click(object sender, RoutedEventArgs e)
        {
            // Сохраняем выбранные блюда (любое может быть null) в общий поднос
            CurrentTray.Soup  = GetSelected(SoupCombo);
            CurrentTray.Main  = GetSelected(MainCombo);
            CurrentTray.Salad = GetSelected(SaladCombo);
            CurrentTray.Drink = GetSelected(DrinkCombo);

            // Нельзя оформить пустой поднос
            if (CurrentTray.GetTotal() == 0)
            {
                MessageBox.Show("Поднос пустой — выберите хотя бы одно блюдо");
                return;
            }

            NavigationService.Navigate(new CheckoutPage());
        }
    }
}
