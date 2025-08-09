int[] heights = new int[6];

Console.Clear();
int number = 1;
while (number <= 6)
{
    Console.Write($"{number}. ");
    string? height_str = Console.ReadLine();
    if (int.TryParse(height_str, out int height))
    {
        heights[number - 1] = height;
        number++;
    }
}

Console.Clear();
foreach (int height in heights)
{
    Console.Write($"{height} - ");
    if (height < 150)
    {
        Console.WriteLine("Short");
    }
    else if (height >= 150 && height <= 170)
    {
        Console.WriteLine("Average");
    }
    else if (height > 170)
    {
        Console.WriteLine("Tall");
    }
}