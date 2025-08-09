int[] numbers = new int[5];

Console.Clear();
int i = 1;
while (i <= 5)
{
    Console.Write($"{i}. ");
    if (int.TryParse(Console.ReadLine(), out int number))
    {
        numbers[i - 1] = number;
        i++;
    }
}

// Count how many are even, odd, and divisible by 5
int even = 0;
int odd = 0;
int isDivisibleBy5 = 0;
foreach (int number in numbers)
{
    if (number % 2 == 0)
    {
        even++;
    }
    else
    {
        odd++;
    }
    if (number % 5 == 0)
    {
        isDivisibleBy5++;
    }
}

Console.Clear();
Console.WriteLine($"Even numbers: {even}");
Console.WriteLine($"Odd numbers: {odd}");
Console.WriteLine($"Numbers that are divisible by 5: {isDivisibleBy5}");