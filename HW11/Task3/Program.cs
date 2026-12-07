using System;

MyList<int> numbers = new MyList<int>();
Console.WriteLine($"Начало: Size = {numbers.Size}, Capacity = {numbers.Capacity}");

for (int i = 1; i <= 5; i++)
    numbers.Add(i * 10);

Console.WriteLine($"После добавления 5 чисел: Size = {numbers.Size}, Capacity = {numbers.Capacity}");
Console.Write("Элементы: ");
for (int i = 0; i < numbers.Size; i++)
    Console.Write(numbers[i] + " ");
Console.WriteLine();

numbers.Erase(1);
Console.Write("После Erase(1): ");
for (int i = 0; i < numbers.Size; i++)
    Console.Write(numbers[i] + " ");
Console.WriteLine();

numbers[0] = 99;
Console.WriteLine($"После изменения первого элемента: {numbers[0]}");

numbers.Capacity = 6;
Console.WriteLine($"Новая вместимость: {numbers.Capacity}");

try
{
    numbers.Capacity = 2;
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Нельзя установить Capacity меньше Size.");
}

try
{
    Console.WriteLine(numbers[100]);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Индекс за пределами логического размера списка.");
}

MyList<string> items = new MyList<string>(2);
items.Add("Меч");
items.Add("Лук");
items.Add("Посох");
Console.WriteLine($"Предметы: {items[0]}, {items[1]}, {items[2]}");
Console.WriteLine($"Size = {items.Size}, Capacity = {items.Capacity}");