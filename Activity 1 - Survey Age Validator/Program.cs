// Declare an integer array for 5 ages.
using System.Security.Cryptography;

int[] ages = new int[5];

// Use a loop to input each age.
Console.Clear();
int number = 1;
while (number <= 5)
{
    Console.Write($"Slot {number}: ");

    // Validate using if-else; re-prompt if invalid.
    if (int.TryParse(Console.ReadLine(), out int age))
    {
        if (age >= 10 && age <= 99)
        {
            ages[number - 1] = age;
            number++;
        }
    }
}

// Print the list of valid ages.
int teenagers = 0;
Console.Clear();
foreach (int age in ages)
{
    Console.WriteLine(age);

    // Highlight how many were teenagers (13-19).
    if (age >= 13 && age <= 19)
    {
        teenagers++;
    }
}
Console.Write($"\nTeenagers: {teenagers}");