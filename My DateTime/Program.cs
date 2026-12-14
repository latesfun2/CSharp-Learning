class Date
{
    int day;
    int month;
    int year;

    // названия месяцев: номер месяца минус 1 = индекс (12 -> dates[11])
    List<string> dates = new List<string> { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };

    // дни в месяцах (февраль 28, високосный учитывается в DaysIn)
    int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

    // Конструктор-"исправитель": любую кривую дату приводит в нормальный вид.
    // Остальные методы просто передают сюда сырую дату (day + 1, day - i и т.д.)
    public Date(int Day, int Month, int Year)
    {
        // 1. месяц больше 12: убираем лишний год
        while (Month > 12)
        {
            Month -= 12;
            Year += 1;
        }

        // 2. дней больше, чем в месяце: переливаем в следующий месяц
        while (Day > DaysIn(Month, Year))
        {
            Day -= DaysIn(Month, Year); // сначала вычитаем дни ТЕКУЩЕГО месяца
            Month += 1;                 // потом переходим дальше

            if (Month > 12)             // месяц мог стать 13, сразу чиним
            {
                Month -= 12;
                Year += 1;
            }
        }

        // 3. дней меньше 1: занимаем дни у предыдущего месяца
        while (Day < 1)
        {
            Month -= 1;                 // шаг назад

            if (Month < 1)              // месяц 0 = декабрь прошлого года
            {
                Month = 12;
                Year -= 1;
            }

            Day += DaysIn(Month, Year); // прибавляем дни ТОГО месяца, куда зашли
        }

        // записываем уже исправленные значения в поля
        day = Day;
        month = Month;
        year = Year;
    }

    // следующий день: конструктор сам исправит переполнение
    public Date Next()
    {
        return new Date(day + 1, month, year);
    }

    // предыдущий день: конструктор сам исправит день 0
    public Date Previous()
    {
        return new Date(day - 1, month, year);
    }

    // вывод в формате "The 31 of December 2000"
    public void Print()
    {
        Console.WriteLine($"The {day} of {dates[month - 1]} {year}");
    }

    // n дней после текущего (каждый на новой строке)
    public void PrintForward(int n)
    {
        for (int i = 1; i <= n; i++)
        {
            new Date(day + i, month, year).Print();
        }
    }

    // n дней перед текущим
    public void PrintBackward(int n)
    {
        for (int i = 1; i <= n; i++)
        {
            new Date(day - i, month, year).Print();
        }
    }

    // сколько дней в месяце в этом году (учитывает високосный февраль)
    // високосный: делится на 4 и не на 100, ИЛИ делится на 400
    int DaysIn(int Month, int Year)
    {
        if (Month == 2)
        {
            if ((Year % 4) == 0 && (Year % 100) != 0 || (Year % 400) == 0)
            {
                return 29;
            }
            else
                return daysInMonth[Month - 1];
        }
        else
            return daysInMonth[Month - 1];
    }
}
