using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Hotels
{
    // Страница одного отеля: описание, средние оценки, форма отзыва и список отзывов.
    public partial class HotelPage : Page
    {
        private readonly Hotel _hotel;   // отель, который открыли (передан из списка)

        public HotelPage(Hotel hotel)
        {
            InitializeComponent();
            _hotel = hotel;

            // Заполняем три выпадающих списка значениями 1..5
            for (int i = 1; i <= 5; i++)
            {
                CleanlinessBox.Items.Add(i);
                ServiceBox.Items.Add(i);
                LocationBox.Items.Add(i);
            }

            ShowHotelInfo();
            LoadReviews();
        }

        // Выводим шапку отеля
        private void ShowHotelInfo()
        {
            NameText.Text = _hotel.Name;
            CityText.Text = _hotel.City;
            DescText.Text = _hotel.Description;
        }

        // Загружаем отзывы и считаем средние оценки
        private void LoadReviews()
        {
            var reviews = Core.GetReviews(_hotel.Id);
            ReviewsList.ItemsSource = reviews;

            if (reviews.Count == 0)
            {
                AverageText.Text = "Пока нет отзывов";
                return;
            }

            // Средние по каждому критерию (1 знак после запятой)
            double avgClean = reviews.Average(r => r.CleanlinessRating);
            double avgService = reviews.Average(r => r.ServiceRating);
            double avgLocation = reviews.Average(r => r.LocationRating);

            AverageText.Text =
                $"Средние оценки — Чистота: {avgClean:0.0}   " +
                $"Сервис: {avgService:0.0}   Расположение: {avgLocation:0.0}";
        }

        // Кнопка "Отправить отзыв"
        private void Send_Click(object sender, RoutedEventArgs e)
        {
            // Должны быть выбраны все три оценки
            if (CleanlinessBox.SelectedItem == null ||
                ServiceBox.SelectedItem == null ||
                LocationBox.SelectedItem == null)
            {
                MessageBox.Show("Поставьте все три оценки");
                return;
            }

            // Текущий пользователь нужен как автор отзыва
            int userId = MainWindow.CurrentUser.Id;

            string error = Core.AddReview(
                _hotel.Id, userId,
                (int)CleanlinessBox.SelectedItem,
                (int)ServiceBox.SelectedItem,
                (int)LocationBox.SelectedItem,
                CommentBox.Text);

            if (error != null)
            {
                MessageBox.Show(error);
                return;
            }

            // Очищаем форму и обновляем список + средние
            CommentBox.Clear();
            CleanlinessBox.SelectedItem = null;
            ServiceBox.SelectedItem = null;
            LocationBox.SelectedItem = null;
            LoadReviews();
        }

        // Кнопка "К списку"
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HotelsPage());
        }
    }
}
