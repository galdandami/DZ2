using System;

// Проект 2. Тумаков — Лабораторная работа 3

// Упражнение 3.1. Перечислимый тип видов банковского счёта
BankAccountType accountType = BankAccountType.Savings;
Console.WriteLine("Упражнение 3.1");
Console.WriteLine($"Вид счёта: {accountType}");

// Упражнение 3.2. Структура банковского счёта
BankAccount account;
account.Number = "40817810099910004444";
account.Type = BankAccountType.Current;
account.Balance = 15000.50m;
Console.WriteLine("Упражнение 3.2");
Console.WriteLine($"Номер счёта: {account.Number}, тип: {account.Type}, баланс: {account.Balance}");

// Домашнее задание 3.1. Перечисление ВУЗ и структура работник
Worker worker;
worker.Name = "Иван Иванов";
worker.University = University.KAI;
Console.WriteLine("Домашнее задание 3.1");
Console.WriteLine($"Работник: {worker.Name}, ВУЗ: {worker.University}");

enum BankAccountType { Current, Savings }

enum University { KSU, KAI, KHTI }

struct BankAccount
{
    public string Number;
    public BankAccountType Type;
    public decimal Balance;
}

struct Worker
{
    public string Name;
    public University University;
}
