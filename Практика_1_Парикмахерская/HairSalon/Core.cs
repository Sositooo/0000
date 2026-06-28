using System;
using System.Collections.Generic;
using System.Linq;

namespace HairSalon
{
    // ВЕСЬ доступ к базе собран здесь. Если на экзамене сменится БД —
    // правим в основном этот файл (имя контекста и имена таблиц/полей).
    //
    // ВАЖНО: классы Master, Hairstyle, Appointment и контекст HairSalonDBEntities
    // создаст сама Visual Studio, когда ты добавишь ADO.NET EDM по базе
    // (см. КАК_ПОДКЛЮЧИТЬ_БД.md). Здесь мы их просто используем.
    public static class Core
    {
        // --- ПРИЧЁСКИ ---

        // Все причёски, отсортированные по цене.
        // ascending=true → по возрастанию, false → по убыванию (кнопка сортировки ↕).
        public static List<Hairstyle> GetHairstyles(bool ascending = true)
        {
            using (var db = new HairSalonDBEntities())   // открыли соединение с базой
            {
                var query = db.Hairstyles.AsQueryable();
                query = ascending
                    ? query.OrderBy(h => h.Price)        // дешёвые сверху
                    : query.OrderByDescending(h => h.Price);
                return query.ToList();                   // выполнили запрос -> список
            }
        }

        // --- МАСТЕРА ---

        public static List<Master> GetMasters()
        {
            using (var db = new HairSalonDBEntities())
                return db.Masters.ToList();
        }

        // --- ЗАНЯТОЕ ВРЕМЯ ---

        // Какие часы у мастера уже заняты в этот день (чтобы не записать двоих на одно время).
        public static List<string> GetBusyTimes(int masterId, DateTime date)
        {
            using (var db = new HairSalonDBEntities())
            {
                return db.Appointments
                    .Where(a => a.MasterId == masterId && a.Date == date.Date)
                    .Select(a => a.Time)
                    .ToList();
            }
        }

        // --- СОЗДАНИЕ ЗАПИСИ ---

        // Записать клиента. hairstyleId = null, если причёску не выбрали (по заданию можно).
        // Возвращает текст ошибки, или null если всё ок.
        public static string CreateAppointment(int masterId, int? hairstyleId,
                                               string clientName, DateTime date, string time)
        {
            if (string.IsNullOrWhiteSpace(clientName))
                return "Введите имя клиента";
            if (string.IsNullOrWhiteSpace(time))
                return "Выберите время";

            using (var db = new HairSalonDBEntities())
            {
                // Проверяем, не занято ли это время у мастера
                bool busy = db.Appointments.Any(a =>
                    a.MasterId == masterId && a.Date == date.Date && a.Time == time);
                if (busy)
                    return "Это время уже занято, выберите другое";

                // Создаём новую запись и кладём в базу
                db.Appointments.Add(new Appointment
                {
                    MasterId    = masterId,
                    HairstyleId = hairstyleId,   // может быть null
                    ClientName  = clientName.Trim(),
                    Date        = date.Date,
                    Time        = time
                });
                db.SaveChanges();                // сохраняем изменения в реальную БД
            }
            return null;                         // null = успех
        }
    }
}
