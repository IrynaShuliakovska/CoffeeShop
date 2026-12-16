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

            // Головне меню програми
            while (running)
            {
                Console.WriteLine("=== Кав'ярня ===");
                Console.WriteLine("1 — Довідка");
                Console.WriteLine("2 — Таблиця вартості напою");
                Console.WriteLine("3 — Таблиця продажів");
                Console.WriteLine("0 — Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        break;

                    case "2":
                        ShowPriceTable();
                        break;

                    case "3":
                        ShowSalesTable();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("До побачення!");
                        break;

                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        break;
                }

                if (running)
                {
                    Pause();
                }
            }
        }

        // Довідка про програму
        static void ShowAbout()
        {
            Console.WriteLine("Тема №30 — Кав'ярня");
            Console.WriteLine("Головна сутність: напій у меню");
            Console.WriteLine("Довідник: категорія напою");

            Console.WriteLine("\nПоля сутності:");
            Console.WriteLine("Код — int");
            Console.WriteLine("Назва — string");
            Console.WriteLine("Об'єм — double");
            Console.WriteLine("Ціна — double");
            Console.WriteLine("Собівартість — double");
            Console.WriteLine("Кількість продажів за день — int");
            Console.WriteLine("Чи є в меню — bool");
            Console.WriteLine("Код категорії напою — int");

            Console.WriteLine("\nПідсумкова величина:");
            Console.WriteLine("Маржинальність кожної позиції та топ продажів.");
        }

        // Табулювання вартості напою
        static void ShowPriceTable()
        {
            double from = 0.1;
            double to = 0.5;
            double price = 200;

            Console.Write("Введіть крок об'єму (наприклад, 0,05): ");

            string input = Console.ReadLine() ?? "";
            input = input.Replace(',', '.');

            // Перевірка правильності кроку
            if (!double.TryParse(input, NumberStyles.Float,
                CultureInfo.InvariantCulture, out double step)
                || double.IsNaN(step)
                || step < 0.001 || step > 0.05)
            {
                Console.WriteLine("Помилка! Крок має бути від 0,001 до 0,05.");
                return;
            }

            Console.WriteLine("\nТаблиця вартості напою");
            Console.WriteLine($"{"Об'єм, л",12}{"Ціна, грн",15}");
            Console.WriteLine(new string('-', 27));

            // Обчислення вартості залежно від об'єму
            for (double x = from; x <= to + 1e-9; x += step)
            {
                double y = x * price;
                Console.WriteLine($"{x,12:F3}{y,15:F2}");
            }
        }

        // Таблиця продажів напоїв за днями
        static void ShowSalesTable()
        {
            string[] drinks =
            {
                "Еспресо",
                "Капучино",
                "Лате",
                "Американо",
                "Мокачино",
                "Раф",
                "Флет-вайт",
                "Какао",
                "Чай",
                "Матча"
            };

            Console.Write("Введіть кількість напоїв (1-10): ");

            // Перевірка кількості рядків
            if (!int.TryParse(Console.ReadLine(), out int rows)
                || rows <= 0 || rows > 10)
            {
                Console.WriteLine("Помилка! Введіть число від 1 до 10.");
                return;
            }

            Console.Write("Введіть кількість днів (1-7): ");

            // Перевірка кількості стовпців
            if (!int.TryParse(Console.ReadLine(), out int cols)
                || cols <= 0 || cols > 7)
            {
                Console.WriteLine("Помилка! Введіть число від 1 до 7.");
                return;
            }

            // Масив підсумків стовпців
            int[] columnTotals = new int[7];
            int grandTotal = 0;

            Console.WriteLine("\nТаблиця продажів напоїв");
            Console.Write($"{"Напій",-14}");

            // Виведення заголовків стовпців
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{"День " + col,9}");
            }

            Console.WriteLine($"{"Разом",9}");
            Console.WriteLine(new string('-', 14 + (cols + 1) * 9));

            // Зовнішній цикл — напої
            for (int row = 0; row < rows; row++)
            {
                int rowTotal = 0;

                Console.Write($"{drinks[row],-14}");

                // Внутрішній цикл — дні
                for (int col = 1; col <= cols; col++)
                {
                    // Умовна кількість продажів
                    int sales = (row + 1) * 3 + col * 2;

                    Console.Write($"{sales,9}");

                    // Накопичення підсумків
                    rowTotal += sales;
                    columnTotals[col - 1] += sales;
                }

                Console.WriteLine($"{rowTotal,9}");
                grandTotal += rowTotal;
            }

            // Виведення підсумкового рядка
            Console.WriteLine(new string('-', 14 + (cols + 1) * 9));
            Console.Write($"{"Разом",-14}");

            for (int col = 0; col < cols; col++)
            {
                Console.Write($"{columnTotals[col],9}");
            }

            // Загальний підсумок
            Console.WriteLine($"{grandTotal,9}");
        }

        // Пауза та очищення екрана
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}