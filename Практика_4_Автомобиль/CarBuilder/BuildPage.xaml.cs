using System.Windows;
using System.Windows.Controls;

namespace CarBuilder
{
    // Страница сборки: выбираем кузов/двигатель/трансмиссию из списков,
    // видим суммарную мощность и цену, даём название и сохраняем сборку.
    public partial class BuildPage : Page
    {
        public BuildPage()
        {
            InitializeComponent();
            LoadComponents();
        }

        // Заполняем выпадающие списки компонентами из базы (через Core)
        private void LoadComponents()
        {
            BodyCombo.ItemsSource = Core.GetBodies();
            EngineCombo.ItemsSource = Core.GetEngines();
            TransmissionCombo.ItemsSource = Core.GetTransmissions();

            // Выбираем первый элемент в каждом списке, чтобы сразу было что считать
            if (BodyCombo.Items.Count > 0) BodyCombo.SelectedIndex = 0;
            if (EngineCombo.Items.Count > 0) EngineCombo.SelectedIndex = 0;
            if (TransmissionCombo.Items.Count > 0) TransmissionCombo.SelectedIndex = 0;
        }

        // При смене любого компонента — пересчитываем итоговые характеристики
        private void Selection_Changed(object sender, SelectionChangedEventArgs e) => Recalc();

        // Считаем суммарную мощность и цену по выбранным компонентам
        private void Recalc()
        {
            // Списки ещё могут быть не созданы при первом вызове из конструктора
            if (PowerText == null) return;

            var body = BodyCombo.SelectedItem as Body;
            var engine = EngineCombo.SelectedItem as Engine;
            var transmission = TransmissionCombo.SelectedItem as Transmission;

            // Мощность даёт двигатель
            int power = engine != null ? engine.Power : 0;

            // Цена = сумма цен трёх компонентов
            decimal price = 0;
            if (body != null) price += body.Price;
            if (engine != null) price += engine.Price;
            if (transmission != null) price += transmission.Price;

            PowerText.Text = power + " л.с.";
            PriceText.Text = price + " руб.";
        }

        // Кнопка "Сохранить сборку"
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var body = BodyCombo.SelectedItem as Body;
            var engine = EngineCombo.SelectedItem as Engine;
            var transmission = TransmissionCombo.SelectedItem as Transmission;

            if (body == null || engine == null || transmission == null)
            {
                MessageBox.Show("Выберите кузов, двигатель и трансмиссию");
                return;
            }

            // Привязываем сборку к текущему вошедшему пользователю
            string error = Core.SaveBuild(
                Core.CurrentUser.Id, NameBox.Text, body.Id, engine.Id, transmission.Id);

            if (error != null) { MessageBox.Show(error); return; }

            MessageBox.Show("Сборка сохранена!");
            // Переходим на список всех сборок, чтобы сразу увидеть результат
            NavigationService.Navigate(new BuildsPage());
        }
    }
}
