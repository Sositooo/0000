using System;
using System.Collections.Generic;
using System.Linq;

namespace Hotels
{
    // ВЕСЬ доступ к базе собран здесь. Если на экзамене сменится БД —
    // правим в основном этот файл (имя контекста и имена таблиц/полей).
    //
    // ВАЖНО: классы User, Hotel, Review и контекст HotelsDBEntities
    // создаст сама Visual Studio, когда ты добавишь ADO.NET EDM по базе
    // (см. КАК_ПОДКЛЮЧИТЬ_БД.md). Здесь мы их просто используем.
    public static class Core
    {
        // --- АВТОРИЗАЦИЯ ---

        // Проверяем логин/пароль. Возвращаем пользователя или null (если не нашли).
        // В реальном проекте пароль надо хешировать и сравнивать хеши,
        // а не открытый текст. Здесь учебный проект — сравниваем как есть.
        public static User Login(string login, string password)
        {
            using (var db = new HotelsDBEntities())
            {
                return db.Users.FirstOrDefault(u =>
                    u.Login == login && u.Password == password);
            }
        }

        // Регистрация нового пользователя.
        // Возвращает текст ошибки, или null если всё ок.
        public static string Register(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login))
                return "Введите логин";
            if (string.IsNullOrWhiteSpace(password))
                return "Введите пароль";

            using (var db = new HotelsDBEntities())
            {
                // Логин должен быть уникальным
                bool exists = db.Users.Any(u => u.Login == login);
                if (exists)
                    return "Такой логин уже занят";

                db.Users.Add(new User
                {
                    Login = login.Trim(),
                    Password = password   // в реальном проекте — хешировать!
                });
                db.SaveChanges();
            }
            return null;                  // null = успех
        }

        // --- ОТЕЛИ ---

        // Список отелей. Если задан search — фильтруем по названию (без учёта регистра).
        public static List<Hotel> GetHotels(string search = null)
        {
            using (var db = new HotelsDBEntities())
            {
                var query = db.Hotels.AsQueryable();
                if (!string.IsNullOrWhiteSpace(search))
                    query = query.Where(h => h.Name.Contains(search));
                return query.OrderBy(h => h.Name).ToList();
            }
        }

        // --- ОТЗЫВЫ ---

        // Все отзывы по одному отелю (свежие сверху).
        public static List<Review> GetReviews(int hotelId)
        {
            using (var db = new HotelsDBEntities())
            {
                return db.Reviews
                    .Where(r => r.HotelId == hotelId)
                    .OrderByDescending(r => r.Date)
                    .ToList();
            }
        }

        // Добавить отзыв с тремя отдельными оценками (каждая 1-5) и текстом.
        // Возвращает текст ошибки, или null если всё ок.
        public static string AddReview(int hotelId, int userId,
                                       int cleanliness, int service, int location,
                                       string comment)
        {
            // Каждая оценка должна быть в диапазоне 1..5
            if (!InRange(cleanliness) || !InRange(service) || !InRange(location))
                return "Оценки должны быть от 1 до 5";

            using (var db = new HotelsDBEntities())
            {
                db.Reviews.Add(new Review
                {
                    HotelId = hotelId,
                    UserId = userId,
                    CleanlinessRating = cleanliness,
                    ServiceRating = service,
                    LocationRating = location,
                    Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim(),
                    Date = DateTime.Now.Date
                });
                db.SaveChanges();
            }
            return null;
        }

        // Проверка, что оценка в диапазоне 1..5
        private static bool InRange(int rating)
        {
            return rating >= 1 && rating <= 5;
        }
    }
}
