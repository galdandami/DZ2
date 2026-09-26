using System;

// Проект 3. Задачи 1-3

Task1();
Task2();
Task3();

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
