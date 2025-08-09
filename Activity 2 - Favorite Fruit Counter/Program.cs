// Use a string array.
string?[] fruits = new string?[5];

// Use a loop.
Console.Clear();
int number = 1;
int apples = 0;
while (number <= 5)
{
    Console.Write($"{number}. ");
    string? fruit = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(fruit))
    {
        fruit = fruit.ToLower(); // Convert input to lower case.
        fruits[number - 1] = fruit;
        number++;

        // Use an if-statement for counting.
        if (fruit == "apple")
        {
            apples++;
        }
    }
}

Console.Clear();
Console.Write($"Apples: {apples}");