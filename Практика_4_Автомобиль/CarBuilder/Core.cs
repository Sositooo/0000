using System;
using System.Collections.Generic;
using System.Linq;

namespace CarBuilder
{
    // ВЕСЬ доступ к базе собран здесь. Если на экзамене сменится БД —
    // правим в основном этот файл (имя контекста и имена таблиц/полей).
    //
    // ВАЖНО: классы User, Body, Engine, Transmission, Build и контекст
    // CarBuilderDBEntities создаст сама Visual Studio, когда ты добавишь
    // ADO.NET EDM по базе (см. КАК_ПОДКЛЮЧИТЬ_БД.md). Здесь мы их используем.
    public static class Core
    {
        // Текущий вошедший пользователь. Храним просто — статическим полем.
        public static User CurrentUser;

        // --- АВТОРИЗАЦИЯ / РЕГИСТРАЦИЯ ---

        // Вход по логину и паролю. Если ок — запоминаем пользователя и возвращаем null.
        // Иначе возвращаем текст ошибки.
        // Пароль сравниваем как обычный текст — это учебный проект.
        // В реальности пароль надо хешировать (например, BCrypt) и сравнивать хеши.
        public static string Login(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return "Введите логин и пароль";

            using (var db = new CarBuilderDBEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Login == login && u.Password == password);
                if (user == null)
                    return "Неверный логин или пароль";

                CurrentUser = user;   // запомнили, кто вошёл
            }
            return null;              // null = успех
        }

        // Регистрация нового пользователя. После успеха сразу считаем его вошедшим.
        public static string Register(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return "Введите логин и пароль";

            using (var db = new CarBuilderDBEntities())
            {
                // Проверяем, что такой логин ещё не занят
                if (db.Users.Any(u => u.Login == login))
                    return "Такой логин уже занят";

                var user = new User
                {
                    Login = login.Trim(),
                    Password = password   // в реальном проекте — хешировать
                };
                db.Users.Add(user);
                db.SaveChanges();

                CurrentUser = user;       // сразу входим под новым пользователем
            }
            return null;
        }

        // --- КОМПОНЕНТЫ (списки для выпадающих меню) ---

        public static List<Body> GetBodies()
        {
            using (var db = new CarBuilderDBEntities())
                return db.Bodies.ToList();
        }

        public static List<Engine> GetEngines()
        {
            using (var db = new CarBuilderDBEntities())
                return db.Engines.ToList();
        }

        public static List<Transmission> GetTransmissions()
        {
            using (var db = new CarBuilderDBEntities())
                return db.Transmissions.ToList();
        }

        // --- СОХРАНЕНИЕ СБОРКИ ---

        // Сохранить сборку текущего пользователя.
        // Возвращает текст ошибки, или null если всё ок.
        public static string SaveBuild(int userId, string name, int bodyId, int engineId, int transmissionId)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Введите название сборки";

            using (var db = new CarBuilderDBEntities())
            {
                db.Builds.Add(new Build
                {
                    UserId = userId,
                    Name = name.Trim(),
                    BodyId = bodyId,
                    EngineId = engineId,
                    TransmissionId = transmissionId,
                    Date = DateTime.Today
                });
                db.SaveChanges();         // сохраняем в реальную БД
            }
            return null;
        }

        // --- ПРОСМОТР ВСЕХ СБОРОК (свои + чужие) ---

        // Простой класс-строка для вывода в таблицу: автор, состав, характеристики.
        // Собираем его из нескольких таблиц, чтобы на странице ничего не считать.
        public class BuildRow
        {
            public string Name { get; set; }          // название сборки
            public string Author { get; set; }        // логин автора
            public string Body { get; set; }          // кузов
            public string Engine { get; set; }        // двигатель
            public string Transmission { get; set; }  // трансмиссия
            public int TotalPower { get; set; }       // суммарная мощность (от двигателя)
            public decimal TotalPrice { get; set; }   // суммарная цена всех компонентов
            public string Date { get; set; }          // дата сборки
        }

        // Все сохранённые сборки с автором, составом и характеристиками.
        // Join'им сборку с её компонентами и пользователем.
        public static List<BuildRow> GetAllBuilds()
        {
            using (var db = new CarBuilderDBEntities())
            {
                // LINQ-join: к каждой сборке подтягиваем автора и три компонента
                var query =
                    from b in db.Builds
                    join u in db.Users          on b.UserId         equals u.Id
                    join body in db.Bodies      on b.BodyId         equals body.Id
                    join eng in db.Engines      on b.EngineId       equals eng.Id
                    join tr in db.Transmissions on b.TransmissionId equals tr.Id
                    select new BuildRow
                    {
                        Name = b.Name,
                        Author = u.Login,
                        Body = body.Name,
                        Engine = eng.Name,
                        Transmission = tr.Name,
                        TotalPower = eng.Power,                            // мощность даёт двигатель
                        TotalPrice = body.Price + eng.Price + tr.Price,    // цена = сумма трёх компонентов
                        Date = b.Date.ToString()
                    };

                return query.ToList();
            }
        }
    }
}
