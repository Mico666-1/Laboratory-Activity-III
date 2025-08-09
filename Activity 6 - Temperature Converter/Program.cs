// Use an array for Celsius inputs
float[] temperatures = new float[5];

Console.Clear();
int number = 1;
while (number <= 5)
{
    Console.Write($"{number}. ");
    string? temperature_str = Console.ReadLine();
    if (float.TryParse(temperature_str, out float temperature))
    {
        temperatures[number - 1] = temperature;
        number++;
    }
}

Console.Clear();
foreach (float celsius in temperatures)
{
    // Convert using formula: F=C*9/5+32
    float fahrenheit = celsius * 9 / 5 + 32;

    // Use if-else to classify
    string? classification = "Unknown";
    if (celsius < 15)
    {
        classification = "Cold";
    }
    else if (celsius > 15 && celsius < 30)
    {
        classification = "Warm";
    }
    else if (celsius > 30)
    {
        classification = "Hot";
    }

    Console.WriteLine($"{celsius}°C = {fahrenheit}°F - {classification}");
}