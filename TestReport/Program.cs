int [] numbers = {4,8,15,16,23,42};
Console.WriteLine("Первый " + numbers[0]);
Console.WriteLine("Последний " + numbers[numbers.Length - 1]);
Console.WriteLine("Количество элементов " + numbers.Length);
numbers [2]= 100;
foreach (int i in numbers)
{
    Console.WriteLine(i);
}
int sum = numbers.Sum();
Console.WriteLine("Сумма "+ sum);
int sum2 = 0;
foreach (int i in numbers)
{
    sum2 += i;
}
Console.WriteLine("Сумма через цикл "  + sum2);