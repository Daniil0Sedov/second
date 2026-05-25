using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TokyoCityApp;
using TokyoCityApp.Models;

namespace TokyoCityApp.Services
{

    // Основной сервис приложения. 
    // Отвечает за работу с данными (хранение, загрузку, сохранение, поиск и вывод).
    public class RestaurantService
    {
        // Пути к бинарным файлам для хранения данных
        private const string CategoryFile = "categories.bin";
        private const string DishFile = "dishes.bin";
        private const string OrderFile = "orders.bin";

        // Коллекции для хранения объектов в оперативной памяти
        public List<Category> Categories { get; private set; } = new();
        public List<Dish> Dishes { get; private set; } = new();
        public List<Order> Orders { get; private set; } = new();


        // Конструктор. При создании объекта автоматически загружает данные из файлов.
        public RestaurantService() => LoadAll();


        // Загружает все данные из бинарных файлов в соответствующие коллекции.
        private void LoadAll()
        {
            Load(CategoryFile, Categories, Category.Read);
            Load(DishFile, Dishes, Dish.Read);
            Load(OrderFile, Orders, Order.Read);
        }


        // Универсальный метод загрузки объектов из бинарного файла.
        private void Load<T>(string filename, List<T> list, Func<BinaryReader, T> readMethod) where T : struct
        {
            list.Clear();
            try
            {
                if (File.Exists(filename))
                {
                    using var reader = new BinaryReader(File.OpenRead(filename));
                    while (reader.BaseStream.Position < reader.BaseStream.Length)
                    {
                        list.Add(readMethod(reader));
                    }
                }
            }
            catch { /* При ошибке загрузки данные не загружаются */ }
        }


        // Сохраняет все данные в бинарные файлы.
        public void SaveAll()
        {
            Save(CategoryFile, Categories, (w, c) => c.Write(w));
            Save(DishFile, Dishes, (w, d) => d.Write(w));
            Save(OrderFile, Orders, (w, o) => o.Write(w));
        }


        // Универсальный метод сохранения объектов в бинарный файл.
        private void Save<T>(string filename, List<T> list, Action<BinaryWriter, T> writeMethod) where T : struct
        {
            try
            {
                using var writer = new BinaryWriter(File.Create(filename));
                foreach (var item in list)
                    writeMethod(writer, item);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения: {ex.Message}");
            }
        }

        // ====================== ДОБАВЛЕНИЕ ДАННЫХ ======================


        // Добавляет новую категорию и сохраняет изменения.
        public void AddCategory(string name, string description)
        {
            int id = Categories.Count > 0 ? Categories.Max(c => c.Id) + 1 : 1;
            Categories.Add(new Category { Id = id, Name = name, Description = description });
            SaveAll();
        }


        // Добавляет новое блюдо и сохраняет изменения.
        public void AddDish(string name, double price, int categoryId, string description)
        {
            int id = Dishes.Count > 0 ? Dishes.Max(d => d.Id) + 1 : 1;
            Dishes.Add(new Dish { Id = id, Name = name, Price = price, CategoryId = categoryId, Description = description });
            SaveAll();
        }


        // Добавляет новый заказ и сохраняет изменения.
        public void AddOrder(int dishId, int quantity, string customerName)
        {
            int id = Orders.Count > 0 ? Orders.Max(o => o.Id) + 1 : 1;
            Orders.Add(new Order
            {
                Id = id,
                DishId = dishId,
                Quantity = quantity,
                OrderDate = DateTime.Now,
                CustomerName = customerName
            });
            SaveAll();
        }

        // ====================== УДАЛЕНИЕ ДАННЫХ ======================

        public void DeleteCategory(int id) { Categories.RemoveAll(c => c.Id == id); SaveAll(); }
        public void DeleteDish(int id) { Dishes.RemoveAll(d => d.Id == id); SaveAll(); }
        public void DeleteOrder(int id) { Orders.RemoveAll(o => o.Id == id); SaveAll(); }

        // ====================== UI МЕТОДЫ ======================

        public void AddCategoryUI()
        {
            Console.Write("Название категории: ");
            string name = Console.ReadLine() ?? "";
            Console.Write("Описание: ");
            string desc = Console.ReadLine() ?? "";
            AddCategory(name, desc);
            SuccessMessage("Категория успешно добавлена!");
        }

        public void AddDishUI()
        {
            Console.Write("Название блюда: ");
            string name = Console.ReadLine() ?? "";
            Console.Write("Цена: ");
            double.TryParse(Console.ReadLine(), out double price);
            Console.Write("ID категории: ");
            int.TryParse(Console.ReadLine(), out int catId);
            Console.Write("Описание: ");
            string desc = Console.ReadLine() ?? "";
            AddDish(name, price, catId, desc);
            SuccessMessage("Блюдо успешно добавлено!");
        }

        public void AddOrderUI()
        {
            Console.Write("ID блюда: ");
            int.TryParse(Console.ReadLine(), out int dishId);
            Console.Write("Количество: ");
            int.TryParse(Console.ReadLine(), out int qty);
            Console.Write("Имя клиента: ");
            string customer = Console.ReadLine() ?? "";
            AddOrder(dishId, qty, customer);
            SuccessMessage("Заказ успешно добавлен!");
        }

        public void DeleteCategoryUI()
        {
            Console.Write("ID категории для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int id)) DeleteCategory(id);
        }

        public void DeleteDishUI()
        {
            Console.Write("ID блюда для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int id)) DeleteDish(id);
        }

        public void DeleteOrderUI()
        {
            Console.Write("ID заказа для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int id)) DeleteOrder(id);
        }

        // ====================== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ВЫВОДА ======================


        // Выводит текст по центру экрана с заданным цветом.
        private static void PrintCentered(string text, ConsoleColor color = ConsoleColor.White)
        {
            Console.ForegroundColor = color;
            int padding = (Console.WindowWidth - text.Length) / 2;
            Console.WriteLine(text.PadLeft(padding + text.Length));
            Console.ResetColor();
        }

        // ====================== ПРОСМОТР ДАННЫХ ======================

        public void ShowCategories()
        {
            Console.WriteLine();
            PrintCentered("=== КАТЕГОРИИ ===", ConsoleColor.Cyan);
            if (Categories.Count == 0)
            {
                PrintCentered("Список категорий пуст.", ConsoleColor.Red);
                return;
            }
            foreach (var c in Categories)
            {
                string line = $"{c.Id}. {c.Name} — {c.Description}";
                PrintCentered(line);
            }
        }


        // Выводит список всех блюд в виде отцентрированной таблицы.
        public void ShowDishes()
        {
            Console.WriteLine();
            PrintCentered("=== МЕНЮ БЛЮД ===", ConsoleColor.Cyan);
            Console.WriteLine();

            const int tableWidth = 82;

            string header = "ID   Название                    Цена          Категория";
            PrintCentered(header, ConsoleColor.Yellow);
            PrintCentered(new string('-', tableWidth));

            foreach (var d in Dishes)
            {
                var cat = Categories.FirstOrDefault(c => c.Id == d.CategoryId);
                string catName = (cat.Id > 0) ? cat.Name : "—";

                string line = string.Format("{0,-4} {1,-25} {2,10:N0} ₽    {3,-20}",
                                            d.Id, d.Name, d.Price, catName);

                if (line.Length > tableWidth)
                    line = line.Substring(0, tableWidth - 3) + "...";

                int padding = (Console.WindowWidth - line.Length) / 2;
                Console.WriteLine(line.PadLeft(padding + line.Length));
            }

            Console.WriteLine();
            PrintCentered(new string('-', tableWidth));
            Console.WriteLine();
        }

        // Выводит переданный список блюд (используется для поиска и сортировки).
        public void ShowDishesCustom(List<Dish> dishesToShow)
        {
            if (dishesToShow.Count == 0)
            {
                PrintCentered("Ничего не найдено.", ConsoleColor.Red);
                return;
            }

            Console.WriteLine();
            PrintCentered($"Найдено блюд: {dishesToShow.Count}", ConsoleColor.Green);
            Console.WriteLine();

            const int tableWidth = 82;

            string header = "ID   Название                    Цена          Категория";
            PrintCentered(header, ConsoleColor.Yellow);
            PrintCentered(new string('-', tableWidth));

            foreach (var d in dishesToShow)
            {
                var cat = Categories.FirstOrDefault(c => c.Id == d.CategoryId);
                string catName = (cat.Id > 0) ? cat.Name : "—";

                string line = string.Format("{0,-4} {1,-25} {2,10:N0} ₽    {3,-20}",
                                            d.Id, d.Name, d.Price, catName);

                if (line.Length > tableWidth)
                    line = line.Substring(0, tableWidth - 3) + "...";

                int padding = (Console.WindowWidth - line.Length) / 2;
                Console.WriteLine(line.PadLeft(padding + line.Length));
            }

            Console.WriteLine();
            PrintCentered(new string('-', tableWidth));
            Console.WriteLine();
        }

        public void ShowOrders()
        {
            Console.WriteLine();
            PrintCentered("=== ЗАКАЗЫ ===", ConsoleColor.Cyan);
            Console.WriteLine();

            if (Orders.Count == 0)
            {
                PrintCentered("Заказов пока нет.", ConsoleColor.Red);
                return;
            }

            foreach (var o in Orders)
            {
                var dish = Dishes.FirstOrDefault(d => d.Id == o.DishId);
                string dishName = (dish.Id > 0) ? dish.Name : "?";
                string line = $"{o.Id}. {o.CustomerName} — {o.Quantity} шт. {dishName} ({o.OrderDate.ToShortDateString()})";
                PrintCentered(line);
            }
        }

        public void ShowStatistics()
        {
            Console.WriteLine();
            PrintCentered("=== СТАТИСТИКА РЕСТОРАНА ===", ConsoleColor.Cyan);
            Console.WriteLine();

            PrintCentered($"Всего категорий: {Categories.Count}");
            PrintCentered($"Всего блюд: {Dishes.Count}");
            PrintCentered($"Всего заказов: {Orders.Count}");
            if (Dishes.Any())
                PrintCentered($"Средняя цена блюда: {Dishes.Average(d => d.Price):N0} ₽");
        }

        private void SuccessMessage(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✅ {text}");
            Console.ResetColor();
            Thread.Sleep(1500);
        }

        // Поиск блюд по названию категории.
        public List<Dish> SearchByCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                return new List<Dish>();

            return Dishes.Where(d =>
            {
                var cat = Categories.FirstOrDefault(c => c.Id == d.CategoryId);
                if (cat.Id == 0) return false;
                return cat.Name.Contains(categoryName, StringComparison.OrdinalIgnoreCase);
            }).ToList();
        }
    }
}