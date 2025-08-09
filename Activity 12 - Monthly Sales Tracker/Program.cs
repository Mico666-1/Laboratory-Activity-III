string[] months = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
float[] sales = new float[12];

Console.Clear();
int number = 1;
while (number <= 12)
{
    Console.Write($"{number}. ");
    string? sale_str = Console.ReadLine();
    if (float.TryParse(sale_str, out float sale))
    {
        if (sale >= 0)
        {
            sales[number - 1] = sale;
            number++;
        }
    }
}

float minimum = 0;
float maximum = 0;
foreach (float sale in sales)
{
    if (sale < minimum)
    {
        minimum = sale;
    }
    if (sale > maximum)
    {
        maximum = sale;
    }
}
float average = 0;
for (int i = 1; i <= 12; i++)
{
    average = average + sales[i - 1];
}
average = average / 12;

int month_index_minimum = 0;
int month_index_maximum = 0;
int index = 0;
foreach (float sale in sales)
{
    if (sale == minimum)
    {
        month_index_minimum = index;
    }
    if (sale == maximum)
    {
        month_index_maximum = index;
    }
}

Console.Clear();
Console.WriteLine($"Minimum: {minimum} - {months[month_index_minimum]}");
Console.WriteLine($"Maximum: {maximum} - {months[month_index_maximum]}");
Console.WriteLine($"Average: {average}");