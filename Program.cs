class Program
{
    // Короткие названия дней по номеру (int)d.DayOfWeek: 0 — воскресенье, 1 — понедельник … 6 — суббота.
    static readonly string[] DayNames = { "вс", "пн", "вт", "ср", "чт", "пт", "сб" };

    // 1) Учебный ли день d. Учимся с понедельника по субботу; воскресенье и праздники из Holidays.Days — не учебные.
    //    Подсказка: d.DayOfWeek == DayOfWeek.Sunday; даты DateOnly сравниваются через == и <.
    static bool IsStudyDay(DateOnly d)
    {
        if (d.DayOfWeek == DayOfWeek.Sunday)
            return false;

        foreach (DateOnly holiday in Holidays.Days)
        {
            if (holiday == d)
                return false;
        }

        return true;
    }

    // 2) Описание дня: "дд.мм.гггг, <день недели>, <какой день>", где <какой день>:
    //    "праздник", если d есть в Holidays.Days (даже если это воскресенье);
    //    иначе "выходной" для воскресенья; иначе "учебный день".
    //    Дата: d.ToString("dd.MM.yyyy"), день недели: DayNames[(int)d.DayOfWeek].
    // Пример: "30.11.2026, пн, учебный день"
    static string Describe(DateOnly d)
    {
        bool isHoliday = false;
        foreach (DateOnly holiday in Holidays.Days)
        {
            if (holiday == d)
            {
                isHoliday = true;
                break;
            }
        }

        string status;
        if (isHoliday)
            status = "праздник";
        else if (d.DayOfWeek == DayOfWeek.Sunday)
            status = "выходной";
        else
            status = "учебный день";

        return $"{d.ToString("dd.MM.yyyy")}, {DayNames[(int)d.DayOfWeek]}, {status}";
    }

    // 3) Дата через n учебных дней после start (сам start не считается, n >= 1).
    //    Пример: AddStudyDays(24.11.2026, 5) → 30.11.2026, потому что 29.11 — воскресенье.
    //    Подсказка: d.AddDays(1) — следующий день.
    static DateOnly AddStudyDays(DateOnly start, int n)
    {
        DateOnly current = start;
        int added = 0;
        while (added < n)
        {
            current = current.AddDays(1);
            if (IsStudyDay(current))
                added++;
        }
        return current;
    }

    // 4) Сколько учебных дней с from по to, обе даты включительно. Если from позже to — 0.
    //    Пример: с 24.11.2026 по 30.11.2026 → 6.
    static int CountStudyDays(DateOnly from, DateOnly to)
    {
        if (from > to)
            return 0;

        int count = 0;
        for (DateOnly d = from; d <= to; d = d.AddDays(1))
        {
            if (IsStudyDay(d))
                count++;
        }
        return count;
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Сегодняшний день: dotnet run -- now
        if (args.Length > 0 && args[0] == "now")
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            DateOnly yearEnd = new DateOnly(today.Year, 12, 31);
            Console.WriteLine($"Сегодня {Describe(today)}");
            Console.WriteLine($"Учебных дней до конца года (по 31.12 включительно): {CountStudyDays(today, yearEnd)}");
            Console.WriteLine($"Через 10 учебных дней: {Describe(AddStudyDays(today, 10))}");
            return;
        }

        Check("IsStudyDay(24.11.2026, вт)", IsStudyDay(new DateOnly(2026, 11, 24)), true);
        Check("IsStudyDay(28.11.2026, сб)", IsStudyDay(new DateOnly(2026, 11, 28)), true);
        Check("IsStudyDay(29.11.2026, вс)", IsStudyDay(new DateOnly(2026, 11, 29)), false);
        Check("IsStudyDay(16.12.2026, праздник)", IsStudyDay(new DateOnly(2026, 12, 16)), false);
        Check("IsStudyDay(01.01.2027, праздник)", IsStudyDay(new DateOnly(2027, 1, 1)), false);

        Check("Describe(30.11.2026)", Describe(new DateOnly(2026, 11, 30)), "30.11.2026, пн, учебный день");
        Check("Describe(29.11.2026)", Describe(new DateOnly(2026, 11, 29)), "29.11.2026, вс, выходной");
        Check("Describe(16.12.2026)", Describe(new DateOnly(2026, 12, 16)), "16.12.2026, ср, праздник");
        Check("Describe(08.03.2026)", Describe(new DateOnly(2026, 3, 8)), "08.03.2026, вс, праздник");

        Check("AddStudyDays(24.11.2026, 1)", AddStudyDays(new DateOnly(2026, 11, 24), 1), new DateOnly(2026, 11, 25));
        Check("AddStudyDays(24.11.2026, 5)", AddStudyDays(new DateOnly(2026, 11, 24), 5), new DateOnly(2026, 11, 30));
        Check("AddStudyDays(15.12.2026, 1)", AddStudyDays(new DateOnly(2026, 12, 15), 1), new DateOnly(2026, 12, 17));
        Check("AddStudyDays(31.12.2026, 1)", AddStudyDays(new DateOnly(2026, 12, 31), 1), new DateOnly(2027, 1, 4));
        Check("AddStudyDays(20.03.2027, 1)", AddStudyDays(new DateOnly(2027, 3, 20), 1), new DateOnly(2027, 3, 24));

        Check("CountStudyDays(24.11.2026, 30.11.2026)", CountStudyDays(new DateOnly(2026, 11, 24), new DateOnly(2026, 11, 30)), 6);
        Check("CountStudyDays(01.12.2026, 31.12.2026)", CountStudyDays(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31)), 26);
        Check("CountStudyDays(17.12.2026, 17.12.2026)", CountStudyDays(new DateOnly(2026, 12, 17), new DateOnly(2026, 12, 17)), 1);
        Check("CountStudyDays(16.12.2026, 16.12.2026)", CountStudyDays(new DateOnly(2026, 12, 16), new DateOnly(2026, 12, 16)), 0);
        Check("CountStudyDays(30.11.2026, 24.11.2026)", CountStudyDays(new DateOnly(2026, 11, 30), new DateOnly(2026, 11, 24)), 0);

        Console.WriteLine();
        DateOnly start = new DateOnly(2026, 12, 19);
        Console.WriteLine("Шесть учебных дней практики, начиная с 19.12.2026:");
        DateOnly day = start;
        for (int i = 1; i <= 6; i++)
        {
            Console.WriteLine($"{i}. {Describe(day)}");
            day = AddStudyDays(day, 1);
        }
        Console.WriteLine($"Первый учебный день 2027 года: {Describe(AddStudyDays(new DateOnly(2026, 12, 31), 1))}");
    }

    static void Check(string what, bool result, bool expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {(result ? "true" : "false")}, ожидалось {(expected ? "true" : "false")} - {status}");
    }

    static void Check(string what, int result, int expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}");
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }

    static void Check(string what, DateOnly result, DateOnly expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {result.ToString("dd.MM.yyyy")}, ожидалось {expected.ToString("dd.MM.yyyy")} - {status}");
    }
}
