using System;
using System.Globalization;
using System.Linq;
using TokyoCityApp.Models;
using TokyoCityApp.Services;

namespace TokyoCityApp
{
    internal class Program
    {
        private static readonly RestaurantService service = new RestaurantService();

        static void Main()
        {
            // Настройка русской локали для корректного отображения цен и дат
            Thread.CurrentThread.CurrentCulture = new CultureInfo("ru-RU");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("ru-RU");

            SeedData();

            while (true)
            {
                Console.Clear();
                PrintHeader();

                // Вывод главного меню
                PrintCentered("ГЛАВНОЕ МЕНЮ", ConsoleColor.Cyan);
                Console.WriteLine();

                string[] mainMenu = {
                    "1. Просмотреть данные",
                    "2. Добавить данные",
                    "3. Удалить данные",
                    "4. Поиск и фильтрация",
                    "5. Статистика",
                    "6. Сортировка",
                    "0. Выход"
                };

                PrintCenteredMenu(mainMenu);

                Console.WriteLine();
                PrintCentered("Выберите опцию: ", ConsoleColor.Yellow);

                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": ViewDataMenu(); break;
                    case "2": AddDataMenu(); break;
                    case "3": DeleteDataMenu(); break;
                    case "4": SearchMenu(); break;
                    case "5": StatisticsMenu(); break;
                    case "6": SortMenu(); break;
                    case "0":
                        return;
                    default:
                        PrintCentered("НЕВЕРНЫЙ ВЫБОР!", ConsoleColor.Red);
                        Thread.Sleep(200);
                        break;
                }
            }
        }

        // ====================== ЦЕНТРИРОВАНИЕ И ОФОРМЛЕНИЕ ======================

        // Выводит шапку программы с оранжевым заголовком
        private static void PrintHeader()
        {
            Console.Clear();
            Console.Write("\u001b[38;2;255;80;0m"); // Оранжевый цвет

            string title = "TOKYO CITY RESTAURANT SYSTEM";
            int width = Console.WindowWidth;
            int padding = (width - title.Length) / 2;

            Console.WriteLine("".PadLeft(width, '='));
            Console.WriteLine(title.PadLeft(padding + title.Length));
            Console.WriteLine("".PadLeft(width, '='));
            Console.Write("\u001b[0m"); // Сброс цвета
        }

        // Выводит текст по центру экрана с заданным цветом
        private static void PrintCentered(string text, ConsoleColor color = ConsoleColor.White)
        {
            Console.ForegroundColor = color;
            int padding = (Console.WindowWidth - text.Length) / 2;
            Console.WriteLine(text.PadLeft(padding + text.Length));
            Console.ResetColor();
        }

        // Выводит список пунктов меню по центру
        private static void PrintCenteredMenu(string[] items)
        {
            foreach (var item in items)
            {
                PrintCentered(item, ConsoleColor.Yellow);
            }
        }

        // ====================== ЗАПОЛНЕНИЕ ТЕСТОВЫМИ ДАННЫМИ ======================

        // Заполняет программу начальными данными (категории и блюда)
        private static void SeedData()
        {
            if (service.Categories.Count == 0)
            {
                service.AddCategory("Sushi Rolls", "Роллы и маки");
                service.AddCategory("Nigiri & Sashimi", "Нигири и сашими");
                service.AddCategory("Ramen & Soups", "Рамен и супы");
                service.AddCategory("Hot Dishes", "Горячие блюда и вок");
                service.AddCategory("Tempura & Appetizers", "Темпура и закуски");
                service.AddCategory("Pizza", "Пицца");
                service.AddCategory("Desserts", "Десерты");
                service.AddCategory("Drinks", "Напитки");
            }

            if (service.Dishes.Count == 0)
            {
                service.AddDish("California Roll", 450, 1, "Классика: авокадо, краб, огурец");
                service.AddDish("Philadelphia Roll", 520, 1, "Лосось, сливочный сыр, авокадо");
                service.AddDish("Spicy Tuna Roll", 550, 1, "Острый тунец, соус спайси");
                service.AddDish("Rainbow Roll", 680, 1, "Авокадо, тунец, лосось, угорь снаружи");
                service.AddDish("Dragon Roll", 720, 1, "Угорь, авокадо, соус унаги");
                service.AddDish("Tiger Roll", 590, 1, "Креветка темпура, авокадо, соус спайси");
                service.AddDish("Salmon Nigiri", 290, 2, "Лосось (2 шт.)");
                service.AddDish("Tuna Nigiri", 320, 2, "Тунец (2 шт.)");
                service.AddDish("Eel Nigiri", 350, 2, "Угорь в соусе унаги (2 шт.)");
                service.AddDish("Salmon Sashimi", 650, 2, "Лосось (6 кусочков)");
                service.AddDish("Tuna Sashimi", 720, 2, "Тунец (6 кусочков)");
                service.AddDish("Tonkotsu Ramen", 690, 3, "Свиной бульон, яйцо, чашу, бамбу");
                service.AddDish("Miso Ramen", 650, 3, "Мисо бульон, курица, кукуруза");
                service.AddDish("Shoyu Ramen", 630, 3, "Соевый бульон, свинина чашу");
                service.AddDish("Chicken Ramen", 590, 3, "Куриный бульон с нежным мясом");
                service.AddDish("Teriyaki Chicken", 690, 4, "Курица в соусе терияки с рисом");
                service.AddDish("Beef Wok", 780, 4, "Говядина с овощами в остром соусе");
                service.AddDish("Shrimp Tempura", 720, 4, "Креветки в темпуре (5 шт.)");
                service.AddDish("Chicken Katsu", 650, 4, "Курица в панировке с рисом");
                service.AddDish("Vegetable Tempura", 490, 5, "Овощи в темпуре");
                service.AddDish("Edamame", 290, 5, "Соя в стручках с солью");
                service.AddDish("Gyoza (Chicken)", 450, 5, "Жареные пельмени (6 шт.)");
                service.AddDish("Margarita Pizza", 590, 6, "Томаты, моцарелла, базилик");
                service.AddDish("Pepperoni Pizza", 690, 6, "Пепперони, сыр, томатный соус");
                service.AddDish("Hawaiian Pizza", 650, 6, "Ветчина, ананас, сыр");
                service.AddDish("Mochi Ice Cream", 320, 7, "Моти с мороженым (3 шт.)");
                service.AddDish("Matcha Cheesecake", 380, 7, "Чизкейк с матча");
                service.AddDish("Chocolate Brownie", 350, 7, "Шоколадный брауни с мороженым");
                service.AddDish("Strawberry Yuzu Lemonade", 250, 8, "Клубника-юдзу");
                service.AddDish("Matcha Latte", 280, 8, "Зелёный чай матча");
                service.AddDish("Coca-Cola", 180, 8, "Кока-кола 0.33");
                service.AddDish("Orange Juice", 220, 8, "Апельсиновый фреш");
                service.AddDish("Green Tea", 150, 8, "Зелёный чай");
            }
        }

        // ====================== ПОДМЕНЮ ======================

        // Меню просмотра всех данных
        private static void ViewDataMenu()
        {
            while (true)
            {
                Console.Clear();
                PrintHeader();
                PrintCentered("ПРОСМОТР ДАННЫХ", ConsoleColor.Cyan);
                Console.WriteLine();

                string[] items = { "1. Категории", "2. Блюда", "3. Заказы", "0. Назад" };
                PrintCenteredMenu(items);

                Console.WriteLine();
                PrintCentered("Выберите: ", ConsoleColor.Yellow);

                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": service.ShowCategories(); break;
                    case "2": service.ShowDishes(); break;
                    case "3": service.ShowOrders(); break;
                    case "0": return;
                    default:
                        PrintCentered("НЕВЕРНЫЙ ВЫБОР!", ConsoleColor.Red);
                        break;
                }
                Console.WriteLine();
                PrintCentered("Нажмите любую клавишу для возврата...");
                Console.ReadKey();
            }
        }

        // Меню добавления новых записей
        private static void AddDataMenu()
        {
            while (true)
            {
                Console.Clear();
                PrintHeader();
                PrintCentered("ДОБАВЛЕНИЕ ДАННЫХ", ConsoleColor.Cyan);
                Console.WriteLine();

                string[] items = { "1. Добавить категорию", "2. Добавить блюдо", "3. Добавить заказ", "0. Назад" };
                PrintCenteredMenu(items);

                Console.WriteLine();
                PrintCentered("Выберите: ", ConsoleColor.Yellow);

                string? ch = Console.ReadLine()?.Trim();

                switch (ch)
                {
                    case "1": service.AddCategoryUI(); break;
                    case "2": service.AddDishUI(); break;
                    case "3": service.AddOrderUI(); break;
                    case "0": return;
                    default:
                        PrintCentered("НЕВЕРНЫЙ ВЫБОР!", ConsoleColor.Red);
                        break;
                }
            }
        }

        // Меню удаления записей
        private static void DeleteDataMenu()
        {
            while (true)
            {
                Console.Clear();
                PrintHeader();
                PrintCentered("УДАЛЕНИЕ ДАННЫХ", ConsoleColor.Cyan);
                Console.WriteLine();

                string[] items = { "1. Удалить категорию", "2. Удалить блюдо", "3. Удалить заказ", "0. Назад" };
                PrintCenteredMenu(items);

                Console.WriteLine();
                PrintCentered("Выберите: ", ConsoleColor.Yellow);

                string? ch = Console.ReadLine()?.Trim();

                switch (ch)
                {
                    case "1": service.DeleteCategoryUI(); break;
                    case "2": service.DeleteDishUI(); break;
                    case "3": service.DeleteOrderUI(); break;
                    case "0": return;
                    default:
                        PrintCentered("НЕВЕРНЫЙ ВЫБОР!", ConsoleColor.Red);
                        break;
                }
            }
        }

        // Меню поиска и фильтрации
        private static void SearchMenu()
        {
            while (true)
            {
                Console.Clear();
                PrintHeader();
                PrintCentered("ПОИСК И ФИЛЬТРАЦИЯ", ConsoleColor.Cyan);
                Console.WriteLine();

                string[] items = {
                    "1. Поиск по названию блюда",
                    "2. Поиск по категории",
                    "3. Поиск по цене (до)",
                    "0. Назад"
                };

                PrintCenteredMenu(items);
                Console.WriteLine();
                PrintCentered("Выберите: ", ConsoleColor.Yellow);

                string? ch = Console.ReadLine()?.Trim();

                switch (ch)
                {
                    case "1":
                        Console.Write("Введите часть названия: ");
                        string nameQuery = Console.ReadLine() ?? "";
                        var byName = service.Dishes.Where(d => d.Name.Contains(nameQuery, StringComparison.OrdinalIgnoreCase)).ToList();
                        service.ShowDishesCustom(byName);
                        break;

                    case "2":
                        Console.Write("Введите название категории: ");
                        string catQuery = Console.ReadLine() ?? "";
                        var byCategory = service.SearchByCategory(catQuery);
                        service.ShowDishesCustom(byCategory);
                        break;

                    case "3":
                        Console.Write("Максимальная цена: ");
                        if (double.TryParse(Console.ReadLine(), out double maxPrice))
                        {
                            var byPrice = service.Dishes.Where(d => d.Price <= maxPrice).ToList();
                            service.ShowDishesCustom(byPrice);
                        }
                        break;

                    case "0": return;
                    default:
                        PrintCentered("НЕВЕРНЫЙ ВЫБОР!", ConsoleColor.Red);
                        break;
                }
                Console.WriteLine("\nНажмите любую клавишу для возврата...");
                Console.ReadKey();
            }
        }

        // Меню сортировки
        private static void SortMenu()
        {
            while (true)
            {
                Console.Clear();
                PrintHeader();
                PrintCentered("СОРТИРОВКА БЛЮД", ConsoleColor.Cyan);
                Console.WriteLine();

                string[] items = {
                    "1. По цене (по возрастанию)",
                    "2. По цене (по убыванию)",
                    "3. По названию (А-Я)",
                    "4. По названию (Я-А)",
                    "0. Назад"
                };

                PrintCenteredMenu(items);
                Console.WriteLine();
                PrintCentered("Выберите: ", ConsoleColor.Yellow);

                string? ch = Console.ReadLine()?.Trim();

                switch (ch)
                {
                    case "1": service.ShowDishesCustom(service.Dishes.OrderBy(d => d.Price).ToList()); break;
                    case "2": service.ShowDishesCustom(service.Dishes.OrderByDescending(d => d.Price).ToList()); break;
                    case "3": service.ShowDishesCustom(service.Dishes.OrderBy(d => d.Name).ToList()); break;
                    case "4": service.ShowDishesCustom(service.Dishes.OrderByDescending(d => d.Name).ToList()); break;
                    case "0": return;
                    default:
                        PrintCentered("НЕВЕРНЫЙ ВЫБОР!", ConsoleColor.Red);
                        break;
                }
                Console.ReadKey();
            }
        }

        // Меню статистики
        private static void StatisticsMenu()
        {
            Console.Clear();
            PrintHeader();
            PrintCentered("СТАТИСТИКА", ConsoleColor.Cyan);
            service.ShowStatistics();
            Console.ReadKey();
        }
    }
}