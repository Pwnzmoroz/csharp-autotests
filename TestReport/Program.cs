string[] results =
{
    "Логин;Passed",
    "Регистрация;Failed",
    "Оплата;Passed",
    "Поиск;Skipped",
    "Профиль;Failed",
    "Дима;Blocked",
    "поиск2"
};
int passed = 0;
int failed = 0;
int skipped = 0;
List<string> failedNames = new();
foreach (string line in results)
{
    string[] parts = line.Split(';');
    if (parts.Length < 2)
    {
        Console.WriteLine("Неверный формат строки: " + line);
        continue;
    }
    string name = parts[0].Trim();
    string status = parts[1].Trim().ToLower();
    Console.WriteLine(name + " -> " + status);
    if (status == "passed")
    {
        passed++;
    }

    else if (status == "failed")
    {
        failed++;
        failedNames.Add(name);
    }

    else if (status == "skipped")
    {
        skipped++;
    }
    else
    {
        Console.WriteLine("Неизвестный статус: " + status);
    }
}

Console.WriteLine("Прошло: " + passed + ", Упало: " + failed + ", Пропущено: " + skipped);
Console.WriteLine("Упавшие тесты:");
foreach (string failedName in failedNames)
{
    Console.WriteLine("- " + failedName);
}