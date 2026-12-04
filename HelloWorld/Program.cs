Console.Write("Температура в градусах Цельсия: ");
double celsius = Convert.ToDouble(Console.ReadLine());

double fahrenheit = celsius * 9 / 5 + 32;

Console.WriteLine($"Температура: {fahrenheit}°F");