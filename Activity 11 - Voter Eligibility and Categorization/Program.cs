string[] names = new string[10];
int[] ages = new int[10];

int number = 1;
while (number <= 10)
{
    string? name;
    Console.Clear();
    Console.WriteLine($"Citizen {number}\n");
    while (true)
    {
        Console.Write("Name: ");
        name = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(name))
        {
            break;
        }
    }
    while (true)
    {
        Console.Write("Age: ");
        string? age_str = Console.ReadLine();
        if (int.TryParse(age_str, out int age))
        {
            if (age > 0 && age < 120)
            {
                names[number - 1] = name;
                ages[number - 1] = age;
                number++;
                break;
            }
        }
    }
}

Console.Clear();
for (int i = 1; i <= 10; i++)
{
    if (ages[i - 1] >= 18)
    {
        Console.WriteLine($"Name: {names[i - 1]}");
        Console.WriteLine($"Age: {ages[i - 1]}");
        if (ages[i - 1] >= 18 && ages[i - 1] <= 30)
        {
            Console.WriteLine("Young Voter");
        }
        else if (ages[i - 1] >= 31 && ages[i - 1] <= 59)
        {
            Console.WriteLine("Mid-age Voter");
        }
        else if (ages[i - 1] >= 60)
        {
            Console.WriteLine("Senior Voter");
        }
        Console.WriteLine();
    }
}