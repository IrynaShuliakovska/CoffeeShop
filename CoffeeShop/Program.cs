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

            while (running)
            {
                Console.WriteLine("=== КАВ'ЯРНЯ ===");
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
                        Console.WriteLine("Поки не зроблено.");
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
                    Console.WriteLine("\nНатисніть будь-яку клавішу...");
                    Console.ReadKey(true);
                    Console.Clear();
                }
            }
        }

        // Довідка про застосунок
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
    }
}