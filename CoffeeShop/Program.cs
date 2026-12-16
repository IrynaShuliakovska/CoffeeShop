using System;
using System.Text;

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
                        Console.WriteLine("Поки не зроблено.");
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("До побачення!");
                        break;

                    default:
                        Console.WriteLine("Немає такого пункту.");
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
            double step = 0.05;
            double price = 200;

            Console.WriteLine("Таблиця вартості напою");
            Console.WriteLine($"{"Об'єм, л",12}{"Ціна, грн",15}");
            Console.WriteLine(new string('-', 27));

            for (double x = from; x <= to + 1e-9; x += step)
            {
                double y = x * price;
                Console.WriteLine($"{x,12:F2}{y,15:F2}");
            }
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