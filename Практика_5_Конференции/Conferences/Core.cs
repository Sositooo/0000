using System;
using System.Collections.Generic;
using System.Linq;

namespace Conferences
{
    // ВЕСЬ доступ к базе собран здесь. Если на экзамене сменится БД —
    // правим в основном этот файл (имя контекста и имена таблиц/полей).
    //
    // ВАЖНО: классы User, Conference, Registration и контекст ConferencesDBEntities
    // создаст сама Visual Studio, когда ты добавишь ADO.NET EDM по базе
    // (см. КАК_ПОДКЛЮЧИТЬ_БД.md). Здесь мы их просто используем.
    public static class Core
    {
        // --- КОНФЕРЕНЦИИ ПО ДАТЕ ---

        // Конференции, которые проходят в выбранный день.
        // Сравниваем по дню: date.Date отбрасывает время (если бы оно было),
        // а в базе поле Date типа DATE — там времени и так нет, так что сравнение точное.
        public static List<Conference> GetConferencesByDate(DateTime date)
        {
            using (var db = new ConferencesDBEntities())   // открыли соединение с базой
            {
                var day = date.Date;                       // только день, без времени
                return db.Conferences
                    .Where(c => c.Date == day)             // конференции в этот день
                    .OrderBy(c => c.Title)
                    .ToList();
            }
        }

        // Все конференции (для страницы "Профили и конференции").
        public static List<Conference> GetAllConferences()
        {
            using (var db = new ConferencesDBEntities())
                return db.Conferences.OrderBy(c => c.Date).ToList();
        }

        // --- ПОЛЬЗОВАТЕЛИ ---

        // Найти пользователя по логину — для АВТОЗАПОЛНЕНИЯ ФИО/email.
        // Вернёт User или null, если такого логина в базе нет.
        public static User GetUserByLogin(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
                return null;

            login = login.Trim();
            using (var db = new ConferencesDBEntities())
                return db.Users.FirstOrDefault(u => u.Login == login);
        }

        // Все пользователи (профили) — для таблицы на странице профилей.
        public static List<User> GetUsers()
        {
            using (var db = new ConferencesDBEntities())
                return db.Users.ToList();
        }

        // --- РЕГИСТРАЦИЯ НА КОНФЕРЕНЦИЮ ---

        // Записать участника на конференцию.
        // userId = null, если пользователь не из базы (ввели ФИО/email вручную).
        // Возвращает текст ошибки, или null если всё ок.
        public static string Register(int conferenceId, int? userId, string fullName, string email)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "Введите ФИО";
            if (string.IsNullOrWhiteSpace(email))
                return "Введите e-mail";

            using (var db = new ConferencesDBEntities())
            {
                // Защита от повторной регистрации того же ФИО на ту же конференцию
                bool already = db.Registrations.Any(r =>
                    r.ConferenceId == conferenceId && r.FullName == fullName);
                if (already)
                    return "Этот участник уже зарегистрирован на конференцию";

                // Создаём регистрацию и кладём в базу
                db.Registrations.Add(new Registration
                {
                    ConferenceId = conferenceId,
                    UserId       = userId,           // может быть null
                    FullName     = fullName.Trim(),
                    Email        = email.Trim(),
                    Date         = DateTime.Now      // время регистрации
                });
                db.SaveChanges();                    // сохраняем изменения в реальную БД
            }
            return null;                             // null = успех
        }
    }
}
