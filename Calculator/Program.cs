// Подключаем инструменты для работы с региональными настройками (запятая или точка в числах)
using System.Globalization;

// Счётчик успешных расчётов. Объявлен до цикла, поэтому сохраняется между кругами
int count = 0;

// Бесконечный цикл: калькулятор работает, пока пользователь не введёт q
while (true)
{
    // Просим ввести первое число (метод ReadInput выводит подсказку и читает ввод)
    string? inputA = ReadInput("Введите число a (или q для выхода): ");

    // Если ввели q или Q (ToLower делает буквы маленькими), выходим из цикла
    if (inputA?.ToLower() == "q")
    {
        break;
    }

    // Пробуем превратить текст в число. Знак ! значит "если НЕ получилось"
    if (!double.TryParse(inputA, CultureInfo.CurrentCulture, out double a))
    {
        Console.WriteLine("Ошибка: первое значение не число");

        // Возвращаемся в начало цикла, остальной код круга пропускаем
        continue;
    }

    // То же самое для второго числа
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

    // Просим ввести операцию
    string? operation = ReadInput("Введите операцию (+,-,*,/):");

    // Вызываем метод расчёта: если вернул true, расчёт удался и результат лежит в result
    if (TryCalculate(a, b, operation, out double result))
    {
        Console.WriteLine("Результат: " + result);

        // Увеличиваем счётчик только при успешном расчёте
        count++;
    }
    else
    {
        // Расчёт не удался. Выясняем причину: деление на ноль или неизвестная операция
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

// После выхода из цикла выводим итог (выполнится один раз)
Console.WriteLine("Выполнено расчётов: " + count);

// Метод выбирает действие по операции и возвращает true (получилось) или false (не получилось).
// Само число отдаёт через out result. Ничего не печатает и про count не знает.
static bool TryCalculate(double x, double y, string? operation, out double result)
{
    // Выбираем действие по значению operation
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
            // Делить на ноль нельзя: записываем заглушку 0 и сообщаем, что не получилось
            if (y == 0)
            {
                result = 0;
                return false;
            }

            result = Divide(x, y);
            return true;

        // Операция не подошла ни под один case
        default:
            result = 0;
            return false;
    }
}

// Возвращает сумму двух чисел
static double Add(double x, double y)
{
    return x + y;
}

// Возвращает разность x - y
static double Subtract(double x, double y)
{
    return x - y;
}

// Возвращает произведение
static double Multiply(double x, double y)
{
    return x * y;
}

// Возвращает частное x / y. Проверка на ноль не здесь, а в TryCalculate
static double Divide(double x, double y)
{
    return x / y;
}

// Выводит подсказку (без перехода на новую строку) и возвращает то, что ввёл пользователь
static string? ReadInput(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine();
}