// Store numbers in an array.
int[] numbers = new int[3];

Console.Clear();
int i = 1;
while (i <= 3)
{
    Console.Write($"{i}. ");
    string? number_str = Console.ReadLine();
    if (int.TryParse(number_str, out int number))
    {
        if (number > 0 && number < 100)
        {
            numbers[i - 1] = number;
            i++;
        }
    }
}

// Use a nested loop for table generation.
Console.Clear();
Console.WriteLine("+-----+-----+-----+-----+-----+-----+-----+-----+-----+-----+");
foreach (int number in numbers)
{
    int dynamicNumber = 0;
    for (i = 1; i <= 10; i++)
    {
        Console.Write($"| {number + dynamicNumber,3} ");
        dynamicNumber = dynamicNumber + number;
    }
    Console.WriteLine("|");
    Console.WriteLine("+-----+-----+-----+-----+-----+-----+-----+-----+-----+-----+");
}