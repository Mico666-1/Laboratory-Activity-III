// Store names in a string array.
string[] names = new string[3];

Console.Clear();
int number = 1;
while (number <= 3)
{
    Console.Write($"{number}. ");
    string? name = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(name))
    {
        names[number - 1] = name;
        number++;
    }
}

Console.Clear();
number = 1;
foreach (string name in names)
{
    // Use string method to access characters and convert casing.
    char first = name[0];
    char last = name[name.Length - 1];
    char FIRST = char.ToUpper(first);
    char LAST = char.ToUpper(last);

    Console.WriteLine($"{number}. {name}, {first}{last}, {FIRST}{LAST}");
    number++;
}