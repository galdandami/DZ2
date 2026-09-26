using System;

// Проект 3. Задачи 1-6

Task1();
Task2();
Task3();
Task4();
Task5();
Task6();

// Задача 1. Тип данных – максимальное значение – минимальное значение
static void Task1()
{
    Console.WriteLine("Задача 1. Информация о каждом типе данных");
    Console.WriteLine($"sbyte   – {sbyte.MaxValue} – {sbyte.MinValue}");
    Console.WriteLine($"byte    – {byte.MaxValue} – {byte.MinValue}");
    Console.WriteLine($"short   – {short.MaxValue} – {short.MinValue}");
    Console.WriteLine($"ushort  – {ushort.MaxValue} – {ushort.MinValue}");
    Console.WriteLine($"int     – {int.MaxValue} – {int.MinValue}");
    Console.WriteLine($"uint    – {uint.MaxValue} – {uint.MinValue}");
    Console.WriteLine($"long    – {long.MaxValue} – {long.MinValue}");
    Console.WriteLine($"ulong   – {ulong.MaxValue} – {ulong.MinValue}");
    Console.WriteLine($"float   – {float.MaxValue} – {float.MinValue}");
    Console.WriteLine($"double  – {double.MaxValue} – {double.MinValue}");
    Console.WriteLine($"decimal – {decimal.MaxValue} – {decimal.MinValue}");
    Console.WriteLine($"char    – {(int)char.MaxValue} – {(int)char.MinValue}");
}

// Задача 2. Ввод имени, города, возраста и PIN-кода
static void Task2()
{
    Console.WriteLine("Задача 2. Ввод данных пользователя");
    Console.Write("Введите имя: ");
    string name = Console.ReadLine();
    Console.Write("Введите город: ");
    string city = Console.ReadLine();
    Console.Write("Введите возраст: ");
    int age = int.Parse(Console.ReadLine());
    Console.Write("Введите PIN-код: ");
    string pin = Console.ReadLine();
    Console.WriteLine($"Вас зовут {name}, вам {age} лет, вы живёте в городе {city}. Ваш PIN-код: {pin}");
}

// Задача 3. Строчные буквы -> заглавные, заглавные -> строчные
static void Task3()
{
    Console.WriteLine("Задача 3. Замена регистра букв");
    Console.Write("Введите строку: ");
    string s = Console.ReadLine();
    string result = "";
    foreach (char c in s)
    {
        if (char.IsUpper(c)) result += char.ToLower(c);
        else if (char.IsLower(c)) result += char.ToUpper(c);
        else result += c;
    }
    Console.WriteLine($"Результат: {result}");
}

// Задача 4. Количество вхождений подстроки в строку
static void Task4()
{
    Console.WriteLine("Задача 4. Количество вхождений подстроки");
    Console.Write("Введите строку: ");
    string text = Console.ReadLine();
    Console.Write("Введите подстроку: ");
    string sub = Console.ReadLine();

    int count = 0;
    for (int i = 0; i <= text.Length - sub.Length; i++)
    {
        bool match = true;
        for (int j = 0; j < sub.Length; j++)
        {
            if (char.ToLower(text[i + j]) != char.ToLower(sub[j]))
            {
                match = false;
                break;
            }
        }
        if (match) count++;
    }
    Console.WriteLine($"Вхождений: {count}");
}

// Задача 5. Расчёт покупки бутылок виски в Duty Free
static void Task5()
{
    Console.WriteLine("Задача 5. Duty Free");
    Console.Write("Введите обычную цену бутылки: ");
    int normPrice = int.Parse(Console.ReadLine());
    Console.Write("Введите скидку в процентах: ");
    int discount = int.Parse(Console.ReadLine());
    Console.Write("Введите стоимость отпуска: ");
    int holidayPrice = int.Parse(Console.ReadLine());

    double saving = normPrice * discount / 100.0; // экономия с одной бутылки
    int bottles = (int)(holidayPrice / saving);   // округление в меньшую сторону
    Console.WriteLine($"Ответ: {bottles} бутылок");
}

// Задача 6. Студенты, напитки и объём выпитого
static void Task6()
{
    Console.WriteLine("Задача 6. Студенты и напитки");

    Student[] students = new Student[5];
    students[0] = new Student { Surname = "Иванов", Name = "Иван", Id = 1, BirthDate = new DateTime(2005, 3, 12), Category = AlcoholCategory.A, Drink = new Drink { Name = "Пиво", AlcoholPercent = 5 }, Volume = 4.5 };
    students[1] = new Student { Surname = "Петров", Name = "Пётр", Id = 2, BirthDate = new DateTime(2004, 7, 25), Category = AlcoholCategory.B, Drink = new Drink { Name = "Вино", AlcoholPercent = 12 }, Volume = 2.0 };
    students[2] = new Student { Surname = "Сидоров", Name = "Саша", Id = 3, BirthDate = new DateTime(2005, 11, 2), Category = AlcoholCategory.C, Drink = new Drink { Name = "Водка", AlcoholPercent = 40 }, Volume = 0.5 };
    students[3] = new Student { Surname = "Кузнецов", Name = "Олег", Id = 4, BirthDate = new DateTime(2004, 1, 30), Category = AlcoholCategory.B, Drink = new Drink { Name = "Виски", AlcoholPercent = 43 }, Volume = 0.7 };
    students[4] = new Student { Surname = "Смирнов", Name = "Дима", Id = 5, BirthDate = new DateTime(2005, 6, 18), Category = AlcoholCategory.D, Drink = new Drink { Name = "Кефир", AlcoholPercent = 0 }, Volume = 3.0 };

    double totalVolume = 0;
    double totalAlcohol = 0;
    foreach (Student s in students)
    {
        totalVolume += s.Volume;
        totalAlcohol += s.Volume * s.Drink.AlcoholPercent / 100;
    }

    foreach (Student s in students)
    {
        double alcohol = s.Volume * s.Drink.AlcoholPercent / 100;
        Console.WriteLine($"{s.Surname} {s.Name} (id {s.Id}, {s.BirthDate:dd.MM.yyyy}), категория {s.Category}, " +
            $"напиток: {s.Drink.Name} ({s.Drink.AlcoholPercent}% спирта), объём: {s.Volume} л");
        Console.WriteLine($"   от общего объёма жидкости: {s.Volume / totalVolume * 100:F1}%, " +
            $"от общего объёма алкоголя: {alcohol / totalAlcohol * 100:F1}%");
    }

    Console.WriteLine($"Общий объём жидкости: {totalVolume} л");
    Console.WriteLine($"Общий объём алкоголя: {totalAlcohol:F2} л ({totalAlcohol / totalVolume * 100:F1}% спирта)");
}

enum AlcoholCategory { A, B, C, D }

struct Drink
{
    public string Name;
    public double AlcoholPercent;
}

struct Student
{
    public string Surname;
    public string Name;
    public int Id;
    public DateTime BirthDate;
    public AlcoholCategory Category;
    public Drink Drink;
    public double Volume;
}
