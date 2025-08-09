using System.Globalization;

string[] passwords = new string[4];

Console.Clear();
int number = 1;
while (number <= 4)
{
    Console.Write($"{number}. ");
    string? password = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(password))
    {
        passwords[number - 1] = password;
        number++;
    }
}

// Use string methods and loops to validate
Console.Clear();
foreach (string password in passwords)
{
    Console.Write(password);
    string validation = "Invalid";
    if (password.Length >= 6)
    {
        foreach (char letter in password)
        {
            if (char.IsUpper(letter))
            {
                validation = "Valid";
            }
        }
    }
    Console.WriteLine($" - {validation}");
}