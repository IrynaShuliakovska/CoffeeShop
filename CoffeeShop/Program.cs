using System;
using System.Text;
using System.Globalization;
using static System.Console;

class Program
{
    const int Capacity = 100, CatCapacity = 20;
    static int[] ids = new int[Capacity], sales = new int[Capacity],
        categories = new int[Capacity];
    static string[] names = new string[Capacity];
    static double[] volumes = new double[Capacity],
        prices = new double[Capacity], costs = new double[Capacity];
    static bool[] available = new bool[Capacity];
    static int count = 0, nextId = 1;

    static int[] catIds = new int[CatCapacity];
    static string[] catNames = new string[CatCapacity];
    static bool[] catActive = new bool[CatCapacity];
    static int catCount = 0, nextCatId = 1;

    static string Ask(string text) { Write(text); return (ReadLine() ?? "").Trim(); }

    static double Number(string label, double min, double max,
        double old = -1, bool integer = false)
    {
        while (true)
        {
            string s = Ask(label + (old >= 0 ? $" [{old}]: " : ": "));
            if (s == "" && old >= 0) return old;
            if (integer)
            {
                if (int.TryParse(s, out int n) && n >= min && n <= max) return n;
            }
            else if (double.TryParse(s.Replace(',', '.'), NumberStyles.Float,
                CultureInfo.InvariantCulture, out double d) && d >= min && d <= max)
                return d;
            WriteLine($"Потрібне число від {min} до {max}.");
        }
    }

    static string Name(string label, string old = "")
    {
        while (true)
        {
            string s = Ask($"{label} [{old}]: ");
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

    static int CategoryIndex(int id)
    {
        for (int i = 0; i < catCount; i++)
            if (catIds[i] == id) return i;
        return -1;
    }

    static string CategoryName(int id)
    {
        int i = CategoryIndex(id);
        return i < 0 ? "(невідома)" : catNames[i];
    }

    static void CreateCategory(string name)
    {
        catIds[catCount] = nextCatId++;
        catNames[catCount] = name;
        catActive[catCount++] = true;
    }

    static void AddCategory()
    {
        if (catCount == CatCapacity) { WriteLine("Довідник заповнений."); return; }
        string name = Name("Назва категорії");
        for (int i = 0; i < catCount; i++)
            if (string.Equals(catNames[i], name, StringComparison.OrdinalIgnoreCase))
            { WriteLine("Така категорія вже є."); return; }
        CreateCategory(name);
        WriteLine("Категорію додано.");
    }

    static void ShowCategories(bool onlyActive = false)
    {
        for (int i = 0; i < catCount; i++)
            if (!onlyActive || catActive[i])
                WriteLine($"{catIds[i]} — {catNames[i]} ({(catActive[i] ? "активна" : "вимкнена")})");
        if (catCount == 0) WriteLine("Довідник порожній.");
        else if (onlyActive && !HasActiveCategory()) WriteLine("Немає активних категорій.");
    }

    static void DisableCategory()
    {
        ShowCategories();
        if (catCount == 0) return;
        int i = CategoryIndex((int)Number("Код категорії", 1, int.MaxValue, -1, true));
        if (i < 0) WriteLine("Категорію не знайдено.");
        else { catActive[i] = false; WriteLine("Категорію вимкнено."); }
    }

    static bool HasActiveCategory()
    {
        for (int i = 0; i < catCount; i++)
            if (catActive[i]) return true;
        return false;
    }

    static int ChooseCategory(int old = 0)
    {
        ShowCategories(true);
        while (true)
        {
            string s = Ask(old == 0 ? "Код категорії: " :
                $"Категорія [{CategoryName(old)}], код або Enter: ");
            if (s == "" && old != 0) return old;
            if (int.TryParse(s, out int id))
            {
                int i = CategoryIndex(id);
                if (i >= 0 && catActive[i]) return id;
            }
            WriteLine("Оберіть активну категорію.");
        }
    }

    static void InputDrink(int i, bool edit)
    {
        names[i] = Name("Назва", edit ? names[i] : "");
        volumes[i] = Number("Об'єм, мл", 1, 2000, edit ? volumes[i] : -1);
        prices[i] = Number("Ціна", 0, 100000, edit ? prices[i] : -1);
        costs[i] = Number("Собівартість", 0, 100000, edit ? costs[i] : -1);
        sales[i] = (int)Number("Продажі", 0, 100000, edit ? sales[i] : -1, true);
        available[i] = YesNo("Є в меню", edit ? (available[i] ? "так" : "ні") : "");
        categories[i] = ChooseCategory(edit ? categories[i] : 0);
    }

    static void AddDrink()
    {
        if (count == Capacity) { WriteLine("Сховище заповнене."); return; }
        if (!HasActiveCategory()) { WriteLine("Немає активних категорій."); return; }
        InputDrink(count, false);
        ids[count++] = nextId++;
        WriteLine("Напій додано.");
    }

    static void Sample(string n, double v, double p, double c, int s, int cat, bool a = true)
    {
        ids[count] = nextId++; names[count] = n; volumes[count] = v;
        prices[count] = p; costs[count] = c; sales[count] = s;
        available[count] = a; categories[count++] = cat;
    }

    static void FillSamples()
    {
        if (catCount != 0 || count != 0)
        { WriteLine("Тестові дані додаються лише у порожнє сховище й довідник."); return; }
        CreateCategory("Кава"); CreateCategory("Какао");
        CreateCategory("Чай"); CreateCategory("Інші");
        Sample("Еспресо", 40, 45, 15, 20, 1);
        Sample("Капучино", 250, 65, 25, 35, 1);
        Sample("Лате", 300, 75, 30, 28, 1);
        Sample("Американо", 150, 50, 18, 15, 1);
        Sample("Какао", 250, 70, 28, 12, 2, false);
        Sample("Чай", 300, 40, 10, 10, 3);
        WriteLine("Додано 4 категорії та 6 напоїв.");
    }

    static void ShowList(string query = "", double from = 0, double to = 100000)
    {
        int found = 0;
        WriteLine($"{"Код",4} {"Назва",-20} {"мл",6} {"Ціна",9} {"Собів.",9} {"Прод.",7} {"Меню",5} {"Категорія",-20}");
        for (int i = 0; i < count; i++)
        {
            if (!names[i].Contains(query) || prices[i] < from || prices[i] > to) continue;
            WriteLine($"{ids[i],4} {names[i],-20} {volumes[i],6:F1} {prices[i],9:F2} " +
                $"{costs[i],9:F2} {sales[i],7} {(available[i] ? "так" : "ні"),5} {CategoryName(categories[i]),-20}");
            found++;
        }
        WriteLine(found == 0 ? "Нічого не знайдено." : $"Знайдено: {found}");
    }

    static void Search()
    {
        string mode = Ask("1 — назва, 2 — ціна: ");
        if (mode == "1")
        {
            string s = Ask("Частина назви: ");
            if (s == "") WriteLine("Введіть назву.");
            else ShowList(s);
        }
        else if (mode == "2")
        {
            double from = Number("Ціна від", 0, 100000), to = Number("Ціна до", 0, 100000);
            if (from > to) WriteLine("Нижня межа більша за верхню.");
            else ShowList("", from, to);
        }
        else WriteLine("Неправильний пункт.");
    }

    static int FindIndex(int id)
    {
        for (int i = 0; i < count; i++) if (ids[i] == id) return i;
        return -1;
    }

    static int SelectDrink()
    {
        if (count == 0) { WriteLine("Сховище порожнє."); return -1; }
        int i = FindIndex((int)Number("Код", 1, int.MaxValue, -1, true));
        if (i < 0) WriteLine("Напою з таким кодом немає.");
        return i;
    }

    static void EditDrink()
    {
        int i = SelectDrink();
        if (i >= 0) { InputDrink(i, true); WriteLine("Запис змінено."); }
    }

    static void DeleteDrink()
    {
        int i = SelectDrink();
        if (i < 0) return;
        if (!YesNo($"Видалити {names[i]}?")) { WriteLine("Скасовано."); return; }
        for (int j = i; j < count - 1; j++)
        {
            ids[j] = ids[j + 1]; names[j] = names[j + 1];
            volumes[j] = volumes[j + 1]; prices[j] = prices[j + 1];
            costs[j] = costs[j + 1]; sales[j] = sales[j + 1];
            available[j] = available[j + 1]; categories[j] = categories[j + 1];
        }
        count--;
        WriteLine($"Запис видалено. Залишилося: {count}");
    }

    static void CalculateSummary(out int n, out double min, out int minId, out double max,
        out int maxId, out double avg, out double[] margins, out int top)
    {
        n = count; min = max = avg = 0; minId = maxId = 0; top = -1;
        margins = new double[Capacity];
        if (count == 0) return;
        min = max = prices[0]; minId = maxId = ids[0]; top = 0;
        double total = 0;
        for (int i = 0; i < count; i++)
        {
            total += prices[i];
            if (prices[i] < min) { min = prices[i]; minId = ids[i]; }
            if (prices[i] > max) { max = prices[i]; maxId = ids[i]; }
            margins[i] = prices[i] == 0 ? 0 : (prices[i] - costs[i]) / prices[i] * 100;
            if (sales[i] > sales[top]) top = i;
        }
        avg = total / count;
    }

    static void Summary()
    {
        if (count == 0) { WriteLine("Сховище порожнє."); return; }
        CalculateSummary(out int n, out double min, out int minId, out double max,
            out int maxId, out double avg, out double[] margins, out int top);
        WriteLine($"Записів: {n}; мінімум: {min:F2} (код {minId}); максимум: {max:F2} (код {maxId})");
        WriteLine($"Середня ціна: {avg:F2} грн");
        for (int i = 0; i < count; i++)
            WriteLine(names[i] + ": " + (prices[i] == 0 ? "маржа не визначена" : $"{margins[i]:F2}%"));
        WriteLine($"Топ продажів: {names[top]} — {sales[top]} шт.");
    }

    static void DirectoryMenu()
    {
        switch (Ask("1 — Перегляд, 2 — Додати, 3 — Вимкнути: "))
        {
            case "1": ShowCategories(); break;
            case "2": AddCategory(); break;
            case "3": DisableCategory(); break;
            default: WriteLine("Неправильний пункт."); break;
        }
    }

    // Один метод для обох режимів
    static int[,] BuildGrid(bool sumSales)
    {
        int[,] grid = new int[catCount, 2];
        for (int k = 0; k < count; k++)
        {
            int row = CategoryIndex(categories[k]);
            int col = available[k] ? 0 : 1;
            if (row >= 0) grid[row, col] += sumSales ? sales[k] : 1;
        }
        return grid;
    }

    // Виведення таблиці та перевірка підсумків
    static void ShowGrid()
    {
        if (catCount == 0) { WriteLine("Довідник порожній."); return; }
        if (count == 0) { WriteLine("Сховище порожнє."); return; }

        string mode = Ask("1 — Кількість, 2 — Сума продажів: ");
        if (mode != "1" && mode != "2")
        { WriteLine("Неправильний пункт."); return; }

        int[,] grid = BuildGrid(mode == "2");
        int cols = grid.GetLength(1);
        int[] colTotals = new int[cols];
        int grandTotal = 0;

        WriteLine($"{"Категорія",-20}{"В меню",12}{"Не в меню",12}{"Разом",12}");

        for (int i = 0; i < grid.GetLength(0); i++)
        {
            int rowTotal = 0;
            Write($"{catNames[i],-20}");

            for (int j = 0; j < cols; j++)
            {
                Write($"{grid[i, j],12}");
                rowTotal += grid[i, j];
                colTotals[j] += grid[i, j];
            }

            WriteLine($"{rowTotal,12}");
            grandTotal += rowTotal;
        }

        int check = 0;
        Write($"{"Разом",-20}");

        for (int j = 0; j < cols; j++)
        {
            Write($"{colTotals[j],12}");
            check += colTotals[j];
        }

        WriteLine($"{grandTotal,12}");
        WriteLine($"Перевірка: {grandTotal} = {check}: " +
            (grandTotal == check ? "так" : "ні"));
    }

    static void Main()
    {
        OutputEncoding = InputEncoding = Encoding.UTF8;
        while (true)
        {
            WriteLine("\n=== Кав'ярня ===");
            WriteLine("1 — Всі напої\n2 — Додати\n3 — Пошук\n4 — Змінити\n5 — Видалити\n6 — Зведена таблиця\n7 — Тестові дані\n8 — Підсумки\n9 — Довідник\n0 — Вихід");
            switch (Ask("Ваш вибір: "))
            {
                case "1": ShowList(); Summary(); break;
                case "2": AddDrink(); break;
                case "3": Search(); break;
                case "4": EditDrink(); break;
                case "5": DeleteDrink(); break;
                case "6": ShowGrid(); break;
                case "7": FillSamples(); break;
                case "8": Summary(); break;
                case "9": DirectoryMenu(); break;
                case "0": return;
                default: WriteLine("Неправильний пункт."); break;
            }
            WriteLine("Натисніть будь-яку клавішу...");
            ReadKey(true); Clear();
        }
    }
}