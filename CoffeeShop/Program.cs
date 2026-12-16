using System;
using System.Text;
using System.Globalization;

namespace CoffeeShop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();
                switch (choice)
                {
                    case "1": ShowAbout(); break;
                    case "2": ShowPriceTable(); break;
                    case "3": ShowSalesTable(); break;
                    case "0": running = false; break;
                    default: ShowInvalidChoice(); break;
                }
                if (running) Pause();
            }
            Console.WriteLine("До побачення!");
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Кав'ярня ===");
            Console.WriteLine("1 — Довідка");
            Console.WriteLine("2 — Таблиця вартості напою");
            Console.WriteLine("3 — Таблиця продажів");
            Console.WriteLine("0 — Вихід");
            Console.Write("Ваш вибір: ");
        }

        static void ShowInvalidChoice()
        {
            Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема №30 — Кав'ярня");
            Console.WriteLine("Головна сутність: напій у меню");
            Console.WriteLine("Довідник: категорія напою");
            Console.WriteLine("Код — int");
            Console.WriteLine("Назва — string");
            Console.WriteLine("Об'єм — double");
            Console.WriteLine("Ціна — double");
            Console.WriteLine("Собівартість — double");
            Console.WriteLine("Кількість продажів за день — int");
            Console.WriteLine("Чи є в меню — bool");
            Console.WriteLine("Код категорії напою — int");
            Console.WriteLine("Маржинальність кожної позиції та топ продажів.");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowPriceTable()
        {
            double from = 0.1, to = 0.5;
            double step = ReadDouble("Введіть крок об'єму (0,001–0,05): ",
                0.001, 0.05);
            PrintPriceTable(from, to, step);
        }

        // Обчислення без виведення на екран
        static double CalculateCost(double volume, double price)
        {
            return volume * price;
        }

        // Табулювання за трьома параметрами
        static void PrintPriceTable(double from, double to, double step)
        {
            Console.WriteLine("\nТаблиця вартості напою");
            Console.WriteLine($"{"Об'єм, л",12}{"Ціна, грн",15}");
            Console.WriteLine(new string('-', 27));
            for (double x = from; x <= to + 1e-9; x += step)
            {
                double y = CalculateCost(x, 200);
                Console.WriteLine($"{x,12:F3}{y,15:F2}");
            }
        }

        static void ShowSalesTable()
        {
            int rows = ReadInt("Введіть кількість напоїв (1-10): ", 1, 10);
            int cols = ReadInt("Введіть кількість днів (1-7): ", 1, 7);
            PrintSalesTable(rows, cols);
        }

        static void PrintSalesTable(int rows, int cols)
        {
            string[] drinks = { "Еспресо", "Капучино", "Лате", "Американо",
                "Мокачино", "Раф", "Флет-вайт", "Какао", "Чай", "Матча" };
            int[] totals = new int[7];
            int grandTotal = 0;
            Console.WriteLine("\nТаблиця продажів напоїв");
            Console.Write($"{"Напій",-14}");
            for (int col = 1; col <= cols; col++)
                Console.Write($"{"День " + col,9}");
            Console.WriteLine($"{"Разом",9}");
            Console.WriteLine(new string('-', 14 + (cols + 1) * 9));
            for (int row = 0; row < rows; row++)
            {
                int rowTotal = 0;
                Console.Write($"{drinks[row],-14}");
                for (int col = 1; col <= cols; col++)
                {
                    int sales = (row + 1) * 3 + col * 2;
                    Console.Write($"{sales,9}");
                    rowTotal += sales;
                    totals[col - 1] += sales;
                }
                Console.WriteLine($"{rowTotal,9}");
                grandTotal += rowTotal;
            }
            Console.WriteLine(new string('-', 14 + (cols + 1) * 9));
            Console.Write($"{"Разом",-14}");
            for (int col = 0; col < cols; col++)
                Console.Write($"{totals[col],9}");
            Console.WriteLine($"{grandTotal,9}");
        }

        // Повторює введення, поки число не буде допустимим
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Replace(',', '.');
                if (!double.TryParse(input, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double value)
                    || double.IsNaN(value))
                    Console.WriteLine("Помилка! Введіть число.");
                else if (value < min || value > max)
                    Console.WriteLine($"Помилка! Межі: {min}–{max}.");
                else return value;
            }
        }

        // Читання цілого числа в заданих межах
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (!int.TryParse(Console.ReadLine(), out int value))
                    Console.WriteLine("Помилка! Введіть ціле число.");
                else if (value < min || value > max)
                    Console.WriteLine($"Помилка! Межі: {min}–{max}.");
                else return value;
            }
        }
    }
}
