using System;

// Проект 1. Работа «Типы данных»: переменные всех основных типов

sbyte numberSByte = -100;
byte numberByte = 255;
short numberShort = -30000;
ushort numberUShort = 65000;
int numberInt = -2000000000;
uint numberUInt = 4000000000;
long numberLong = -9000000000000000000;
ulong numberULong = 18000000000000000000;
float numberFloat = 3.14f;
double numberDouble = 3.141592653589793;
decimal numberDecimal = 3.14159265358979323846m;
char symbol = 'A';
bool flag = true;
string text = "Привет, мир!";

Console.WriteLine($"sbyte   : {numberSByte}");
Console.WriteLine($"byte    : {numberByte}");
Console.WriteLine($"short   : {numberShort}");
Console.WriteLine($"ushort  : {numberUShort}");
Console.WriteLine($"int     : {numberInt}");
Console.WriteLine($"uint    : {numberUInt}");
Console.WriteLine($"long    : {numberLong}");
Console.WriteLine($"ulong   : {numberULong}");
Console.WriteLine($"float   : {numberFloat}");
Console.WriteLine($"double  : {numberDouble}");
Console.WriteLine($"decimal : {numberDecimal}");
Console.WriteLine($"char    : {symbol}");
Console.WriteLine($"bool    : {flag}");
Console.WriteLine($"string  : {text}");
