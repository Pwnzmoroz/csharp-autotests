using System.Globalization;
Console.WriteLine("Введите число a:");
string? inputA = Console.ReadLine();
if (!double.TryParse(inputA,CultureInfo.CurrentCulture, out double a))
{
    Console.WriteLine("Ошибка: первое млшзначение не число");
}

Console.WriteLine("Введите число b:");
string? inputB = Console.ReadLine();
if (!double.TryParse(inputB,CultureInfo.CurrentCulture, out double b))
{
    Console.WriteLine("Ошибка: второе значение не число");
    return;
}

Console.WriteLine("Введите операцию (+,-,*,/):");
string? operation = Console.ReadLine();
if (operation == "+")
{
    Console.WriteLine("Число, сложение a + b: " + (a + b));
}
else if (operation == "-")
{
    Console.WriteLine("Разность a-b: " + (a - b));
}
else if (operation == "*")
{
    Console.WriteLine("Умножение a*b: " + (a * b));
}
else if (operation == "/")
{
    if (b == 0)

    {
        Console.WriteLine("Ошибка: делить на ноль нельзя.");
    }
    else
    {
        Console.WriteLine("Деление a/b: " + (a / b));
    }
}
else
{
    Console.WriteLine("Неизвестная операция");
}