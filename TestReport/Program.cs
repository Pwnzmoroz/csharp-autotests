// Исходные данные: каждая строка это "название теста;статус"
string[] results =
{
    "Логин;Passed",
    "Регистрация;Failed",
    "Оплата;Passed",
    "Поиск;Skipped",
    "Профиль;Failed",
    "Дима;Blocked",
    "поиск2",            // строка без ";" (проверка защиты от кривых данных)
    "Корзина;Blocked"
};

// Словарь для подсчёта: ключ это статус, значение это сколько раз он встретился
Dictionary<string, int> stats = new();

// Список, куда складываем названия упавших тестов
List<string> failedNames = new();

// Перебираем строки из массива results по одной
foreach (string line in results)
{
    // Режем строку по ";" на кусочки: parts[0] это название, parts[1] это статус
    string[] parts = line.Split(';');

    // Если кусочков меньше двух, статуса нет: parts[1] не существует
    if (parts.Length < 2)
    {
        // Сообщаем о кривой строке
        Console.WriteLine("Неверный формат строки: " + line);

        // Переходим к следующей строке, остаток круга пропускаем
        continue;
    }

    // Название теста без лишних пробелов по краям
    string name = parts[0].Trim();

    // Статус без пробелов и маленькими буквами, чтобы "Passed" и "passed" считались одним и тем же
    string status = parts[1].Trim().ToLower();

    // Выводим разобранную строку для наглядности
    Console.WriteLine(name + " -> " + status);

    // Если такого статуса в словаре ещё нет...
    if (!stats.ContainsKey(status))
    {
        // ...создаём запись для него с нулевым количеством
        stats[status] = 0;
    }

    // Увеличиваем количество этого статуса на 1
    stats[status]++;

    // Если тест упал...
    if (status == "failed")
    {
        // ...запоминаем его название в списке упавших
        failedNames.Add(name);
    }
}

// Выводим статистику: перебираем все пары "статус и количество" в словаре
Console.WriteLine("Статистика:");
foreach (var pair in stats)
{
    // pair.Key это статус, pair.Value это количество
    Console.WriteLine(pair.Key + ": " + pair.Value);
}

// Выводим названия упавших тестов из списка
Console.WriteLine("Упавшие тесты:");
foreach (string failedName in failedNames)
{
    Console.WriteLine("- " + failedName);
}