string[] candidates = new string[10];

Console.Clear();
int number = 1;
while (number <= 10)
{
    // Input 10 votes using string array.
    Console.Write($"{number}. ");
    string? name = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(name))
    {
        name = name.ToLower(); // Convert case for comparison.
        candidates[number - 1] = name;
        number++;
    }
}

// Use conditional logic to count each candidate's votes
int steve = 0;
int garrett = 0;
int henry = 0;
foreach (string candidate in candidates)
{
    if (candidate == "steve")
    {
        steve++;
    }
    else if (candidate == "garrett")
    {
        garrett++;
    }
    else if (candidate == "henry")
    {
        henry++;
    }
}

Console.Clear();
Console.WriteLine($"Steve: {steve}");
Console.WriteLine($"Garrett: {garrett}");
Console.WriteLine($"Henry: {henry}");