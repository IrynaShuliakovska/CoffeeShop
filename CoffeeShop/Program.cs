using System;
using System.Text;
using System.Globalization;
using static System.Console;

class Program
{
    const int Capacity = 100;
    static int[] ids = new int[Capacity], sales = new int[Capacity],
        categories = new int[Capacity];
    static string[] names = new string[Capacity];
    static double[] volumes = new double[Capacity],
        prices = new double[Capacity], costs = new double[Capacity];
    static bool[] available = new bool[Capacity];
    static int count = 0, nextId = 1;

    static string Ask(string text)
    {
        Write(text);
        return (ReadLine() ?? "").Trim();
    }

    static double Number(string label, double min, double max,
        double old = -1, bool integer = false)
    {
        while (true)
        {
            string s = Ask(label + (old >= 0 ? $" [{old}]: " : ": "));
            if (s == "" && old >= 0) return old;

            if (integer)
            {
                if (int.TryParse(s, out int n) && n >= min && n <= max)
                    return n;
            }
            else if (double.TryParse(s.Replace(',', '.'), NumberStyles.Float,
                CultureInfo.InvariantCulture, out double d) && d >= min && d <= max)
                return d;

            WriteLine($"Потрібне число від {min} до {max}.");
        }
    }

    static string Name(string old = "")
    {
        while (true)
        {
            string s = Ask($"Назва [{old}]: ");
            if (s == "" && old != "") return old;
            if (s.Length >= 2 && s.Length <= 20) return s;
            WriteLine("Введіть 2–20 символів.");
        }
    }

    static bool YesNo(string label, string old = "")
    {
        while (true)
        {
            string s = Ask(label + $" [{old}] (так/ні): ").ToLower();
            if (s == "" && old != "") return old == "так";
            if (s == "так" || s == "ні") return s == "так";
            WriteLine("Введіть так або ні.");
        }
    }

    static void InputDrink(int i, bool edit)
    {
        names[i] = Name(edit ? names[i] : "");
        volumes[i] = Number("Об'єм, мл", 1, 2000, edit ? volumes[i] : -1);
        prices[i] = Number("Ціна", 0, 100000, edit ? prices[i] : -1);
        costs[i] = Number("Собівартість", 0, 100000, edit ? costs[i] : -1);
        sales[i] = (int)Number("Продажі", 0, 100000,
            edit ? sales[i] : -1, true);
        available[i] = YesNo("Є в меню", edit ? (available[i] ? "так" : "ні") : "");
        categories[i] = (int)Number("Категорія", 1, 100,
            edit ? categories[i] : -1, true);
    }

    static void AddDrink()
    {
        if (count == Capacity)
        {
            WriteLine("Сховище заповнене.");
            return;
        }
        InputDrink(count, false);
        ids[count++] = nextId++;
        WriteLine("Напій додано.");
    }

    static void Sample(string n, double v, double p, double c, int s, int cat)
    {
        ids[count] = nextId++;
        names[count] = n;
        volumes[count] = v;
        prices[count] = p;
        costs[count] = c;
        sales[count] = s;
        available[count] = true;
        categories[count++] = cat;
    }

    static void FillSamples()
    {
        if (Capacity - count < 6)
        {
            WriteLine("Недостатньо місця.");
            return;
        }

        Sample("Еспресо", 40, 45, 15, 20, 1);
        Sample("Капучино", 250, 65, 25, 35, 1);
        Sample("Лате", 300, 75, 30, 28, 1);
        Sample("Американо", 150, 50, 18, 15, 1);
        Sample("Какао", 250, 70, 28, 12, 2);
        Sample("Чай", 300, 40, 10, 10, 3);
        WriteLine("Додано 6 напоїв.");
    }

    static void ShowList(string query = "", double from = 0, double to = 100000)
    {
        int found = 0;

        for (int i = 0; i < count; i++)
        {
            if (!names[i].Contains(query) || prices[i] < from || prices[i] > to)
                continue;

            if (found == 0)
                WriteLine($"{"Код",4} {"Назва",-20} {"мл",7} {"Ціна",10} " +
                    $"{"Собів.",10} {"Продажі",8} {"Меню",5} {"Кат.",5}");

            WriteLine($"{ids[i],4} {names[i],-20} {volumes[i],7:F1} " +
                $"{prices[i],10:F2} {costs[i],10:F2} {sales[i],8} " +
                $"{(available[i] ? "так" : "ні"),5} {categories[i],5}");
            found++;
        }

        WriteLine(found == 0 ? "Нічого не знайдено." : $"Знайдено: {found}");
    }

    static void Search()
    {
        string mode = Ask("1 — назва, 2 — ціна: ");

        if (mode == "1")
        {
            string text = Ask("Частина назви: ");
            if (text == "") WriteLine("Введіть назву.");
            else ShowList(text);
        }
        else if (mode == "2")
        {
            double from = Number("Ціна від", 0, 100000);
            double to = Number("Ціна до", 0, 100000);

            if (from > to)
                WriteLine("Нижня межа більша за верхню.");
            else ShowList("", from, to);
        }
        else WriteLine("Неправильний пункт.");
    }

    static double Margin(int i)
    {
        return prices[i] > 0 ? (prices[i] - costs[i]) / prices[i] * 100 : 0;
    }

    static int FindIndex(int id)
    {
        for (int i = 0; i < count; i++)
            if (ids[i] == id) return i;
        return -1;
    }

    static int SelectDrink()
    {
        if (count == 0)
        {
            WriteLine("Сховище порожнє.");
            return -1;
        }

        int i = FindIndex((int)Number("Код", 1, int.MaxValue, -1, true));

        if (i < 0) WriteLine("Напою з таким кодом немає.");
        return i;
    }

    static void EditDrink()
    {
        int i = SelectDrink();
        if (i < 0) return;

        InputDrink(i, true);
        WriteLine("Запис змінено.");
    }

    static void DeleteDrink()
    {
        int i = SelectDrink();
        if (i < 0) return;

        if (!YesNo($"Видалити {names[i]}?"))
        {
            WriteLine("Скасовано.");
            return;
        }

        for (int j = i; j < count - 1; j++)
        {
            ids[j] = ids[j + 1];
            names[j] = names[j + 1];
            volumes[j] = volumes[j + 1];
            prices[j] = prices[j + 1];
            costs[j] = costs[j + 1];
            sales[j] = sales[j + 1];
            available[j] = available[j + 1];
            categories[j] = categories[j + 1];
        }

        count--;
        WriteLine($"Запис видалено. Залишилося: {count}");
    }

    // Підсумкові розрахунки за один прохід
    static void CalculateSummary(out int n, out double min, out int minId,
        out double max, out int maxId, out double avg,
        out double[] margins, out int top)
    {
        n = count;
        min = max = avg = 0;
        minId = maxId = 0;
        margins = new double[Capacity];
        top = -1;

        if (count == 0) return;

        min = max = prices[0];
        minId = maxId = ids[0];
        top = 0;
        double total = 0;

        for (int i = 0; i < count; i++)
        {
            total += prices[i];

            if (prices[i] < min)
            {
                min = prices[i];
                minId = ids[i];
            }

            if (prices[i] > max)
            {
                max = prices[i];
                maxId = ids[i];
            }

            margins[i] = Margin(i);
            if (sales[i] > sales[top]) top = i;
        }

        avg = total / count;
    }

    static void Summary()
    {
        CalculateSummary(out int n, out double min, out int minId,
            out double max, out int maxId, out double avg,
            out double[] margins, out int top);

        if (n == 0)
        {
            WriteLine("Сховище порожнє.");
            return;
        }

        WriteLine($"Записів: {n}");
        WriteLine($"Мінімум: {min:F2} грн, код {minId}");
        WriteLine($"Максимум: {max:F2} грн, код {maxId}");
        WriteLine($"Середня ціна: {avg:F2} грн");

        for (int i = 0; i < n; i++)
            WriteLine(names[i] + ": " +
                (prices[i] == 0 ? "маржа не визначена" : $"{margins[i]:F2}%"));

        WriteLine($"Топ продажів: {names[top]} — {sales[top]} шт.");
    }

    static void Main()
    {
        OutputEncoding = InputEncoding = Encoding.UTF8;

        while (true)
        {
            WriteLine("\n=== Кав'ярня ===");
            WriteLine("1 — Всі напої\n2 — Додати\n3 — Пошук\n4 — Змінити\n5 — Видалити\n6 — Підсумки\n7 — Тестові напої\n0 — Вихід");

            switch (Ask("Ваш вибір: "))
            {
                case "1":
                    if (count == 0) WriteLine("Сховище порожнє.");
                    else { ShowList(); Summary(); }
                    break;
                case "2": AddDrink(); break;
                case "3": Search(); break;
                case "4": EditDrink(); break;
                case "5": DeleteDrink(); break;
                case "6": Summary(); break;
                case "7": FillSamples(); break;
                case "0": return;
                default: WriteLine("Неправильний пункт."); break;
            }

            WriteLine("Натисніть будь-яку клавішу...");
            ReadKey(true);
            Clear();
        }
    }
}