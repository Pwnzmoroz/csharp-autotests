using System.Globalization;

int count = 0;
while (true)
{
    Console.WriteLine("Введите число a (или q для выхода):");
    string? inputA = Console.ReadLine();
    if (inputA?.ToLower() == "q")
    {
        break;
    }

    if (!double.TryParse(inputA, CultureInfo.CurrentCulture, out double a))
    {
        Console.WriteLine("Ошибка: первое значение не число");
        continue;
    }

    Console.WriteLine("Введите число b (или q для выхода):");
    string? inputB = Console.ReadLine();
    if (inputB?.ToLower() == "q")
    {
        break;
    }

    if (!double.TryParse(inputB, CultureInfo.CurrentCulture, out double b))
    {
        Console.WriteLine("Ошибка: второе значение не число");
        continue;
    }

    Console.WriteLine("Введите операцию (+,-,*,/):");
    string? operation = Console.ReadLine();
    switch (operation)
    {
        case "+":
            Console.WriteLine("Сумма: " + (a + b));
            count++;
            break;
        case "-":
            Console.WriteLine("Разность: " + (a - b));
            count++;
            break;
        case "*":
            Console.WriteLine("Умножение a*b: " + (a * b));
            count++;
            break;

        case "/":

            if (b == 0)

            {
                Console.WriteLine("Ошибка: делить на ноль нельзя.");
            }
            else
            {
                Console.WriteLine("Деление a/b: " + (a / b));
                count++;
            }

            break;
        default:

            Console.WriteLine("Неизвестная операция");
            break;
    }
}

Console.WriteLine("Выполнено расчетов: " + count);