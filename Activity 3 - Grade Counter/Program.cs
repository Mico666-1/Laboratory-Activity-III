float[] grades = new float[5];

// Store 5 float scores.
Console.Clear();
int number = 1;
while (number <= 5)
{
    Console.Write($"{number}. ");
    if (float.TryParse(Console.ReadLine(), out float grade))
    {
        if (grade >= 0 && grade <= 100)
        {
            grades[number - 1] = grade;
            number++;
        }
    }
}

Console.Clear();
number = 1;
foreach (float grade in grades)
{
    char letter = 'F';

    // Use if-else to convert to letter grades (A, B, C, D, F).
    if (grade >= 90 && grade <= 100)
    {
        letter = 'A';
    }
    else if (grade >= 80)
    {
        letter = 'B';
    }
    else if (grade >= 70)
    {
        letter = 'C';
    }
    else if (grade >= 60)
    {
        letter = 'D';
    }

    Console.Write($"{number}. {letter} - ");

    // Use switch-case to print personalized feedback per grade.
    switch (letter)
    {
        case 'A':
            Console.WriteLine("Congratulations!");
            break;
        case 'B':
            Console.WriteLine("Very Good!");
            break;
        case 'C':
            Console.WriteLine("Good");
            break;
        case 'D':
            Console.WriteLine("OK");
            break;
        default:
            Console.WriteLine("You have failed!");
            break;
    }
    number++;
}