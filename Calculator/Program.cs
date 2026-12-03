using System.Globalization;

int count = 0;
while (true)
{
    string? inputA = ReadInput("Введите число a (или q для выхода): ");
    if (inputA?.ToLower() == "q")
    {
        break;
    }

    if (!double.TryParse(inputA, CultureInfo.CurrentCulture, out double a))
    {
        Console.WriteLine("Ошибка: первое значение не число");
        continue;
    }
    string? inputB = ReadInput("Введите число b (или q для выхода): ");
    if (inputB?.ToLower() == "q")
    {
        break;
    }

    if (!double.TryParse(inputB, CultureInfo.CurrentCulture, out double b))
    {
        Console.WriteLine("Ошибка: второе значение не число");
        continue;
    }


    string? operation = ReadInput("Введите операцию (+,-,*,/):");
    if (TryCalculate(a, b, operation, out double result))
    {
        Console.WriteLine("Результат: " + result);
        count++;
    }
    else
    {
        if (operation == "/" && b == 0)
        {
            Console.WriteLine("Ошибка: делить на 0 нельзя");
        }
        else
        {
            Console.WriteLine("Ошибка: неизвестная операция");
        }
    }
}

Console.WriteLine("Выполнено расчётов: " + count);

static bool TryCalculate(double x, double y, string? operation, out double result)
{
    switch (operation)
    {
        case "+":
            result = Add(x, y);
            return true;
        case "-":
            result = Subtract(x, y);
            return true;
        case "*":
            result = Multiply(x, y);
            return true;
        case "/":

            if (y == 0)

            {
                result = 0;
                return false;
            }

            result = Divide(x, y);
            return true;

        default:
            result = 0;
            return false;
    }
}

static double Add(double x, double y)
{
    return x + y;
}

static double Subtract(double x, double y)
{
    return x - y;
}

static double Multiply(double x, double y)
{
    return x * y;
}

static double Divide(double x, double y)
{
    return x / y;
}

static string? ReadInput(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine();
}