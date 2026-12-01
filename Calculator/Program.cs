Console.WriteLine("Введите число a:");
string? inputA = Console.ReadLine();
Console.WriteLine("Введите число b:");
string? inputB = Console.ReadLine();
double a = double.Parse(inputA!);
double b = double.Parse(inputB!);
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