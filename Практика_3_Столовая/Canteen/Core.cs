using System;
using System.Collections.Generic;
using System.Linq;

namespace Canteen
{
    // ВЕСЬ доступ к базе собран здесь. Если на экзамене сменится БД —
    // правим в основном этот файл (имя контекста и имена таблиц/полей).
    //
    // ВАЖНО: классы Dish, Combo, Seat, Order и контекст CanteenDBEntities
    // создаст сама Visual Studio, когда ты добавишь ADO.NET EDM по базе
    // (см. КАК_ПОДКЛЮЧИТЬ_БД.md). Здесь мы их просто используем.
    public static class Core
    {
        // --- БЛЮДА ---

        // Все блюда (для общего меню).
        public static List<Dish> GetDishes()
        {
            using (var db = new CanteenDBEntities())   // открыли соединение с базой
                return db.Dishes.ToList();
        }

        // Блюда одного типа: "Суп" / "Второе" / "Салат" / "Напиток".
        // Нужно для выпадающих списков на сборке подноса.
        public static List<Dish> GetDishesByType(string type)
        {
            using (var db = new CanteenDBEntities())
                return db.Dishes.Where(d => d.Type == type).ToList();
        }

        // --- ГОТОВЫЕ КОМБО ---

        public static List<Combo> GetCombos()
        {
            using (var db = new CanteenDBEntities())
                return db.Combos.ToList();
        }

        // --- МЕСТА ---

        // Только свободные места (IsOccupied = false) — их предлагаем гостю при заказе.
        public static List<Seat> GetFreeSeats()
        {
            using (var db = new CanteenDBEntities())
                return db.Seats.Where(s => !s.IsOccupied).ToList();
        }

        // --- СОЗДАНИЕ ЗАКАЗА ---

        // Оформить заказ: добавить запись в Orders, пометить место занятым, сохранить.
        // Возвращает текст ошибки, или null если всё ок.
        public static string CreateOrder(int seatId, decimal totalPrice, string paymentMethod)
        {
            using (var db = new CanteenDBEntities())
            {
                // Находим выбранное место и проверяем, что оно ещё свободно
                var seat = db.Seats.FirstOrDefault(s => s.Id == seatId);
                if (seat == null)
                    return "Место не найдено";
                if (seat.IsOccupied)
                    return "Это место уже занято, выберите другое";

                // Создаём заказ
                db.Orders.Add(new Order
                {
                    SeatId        = seatId,
                    TotalPrice    = totalPrice,
                    PaymentMethod = paymentMethod,
                    Date          = DateTime.Now
                });

                // Помечаем место занятым, чтобы его больше не предлагали
                seat.IsOccupied = true;

                db.SaveChanges();   // сохраняем заказ + занятость одним разом
            }
            return null;            // null = успех
        }
    }

    // Собранный игроком поднос. Храним выбранные блюда в статике, чтобы
    // передавать их между страницами (TrayPage -> CheckoutPage) без лишних
    // конструкторов. Любое поле может быть null — этот тип блюда пропущен.
    public static class CurrentTray
    {
        public static Dish Soup;     // суп (или null)
        public static Dish Main;     // второе
        public static Dish Salad;    // салат
        public static Dish Drink;    // напиток

        // Текущая сумма подноса = сумма цен выбранных (не null) блюд.
        public static decimal GetTotal()
        {
            decimal sum = 0;
            if (Soup  != null) sum += Soup.Price;
            if (Main  != null) sum += Main.Price;
            if (Salad != null) sum += Salad.Price;
            if (Drink != null) sum += Drink.Price;
            return sum;
        }

        // Очистить поднос (например, после успешного заказа).
        public static void Clear()
        {
            Soup = Main = Salad = Drink = null;
        }
    }
}
