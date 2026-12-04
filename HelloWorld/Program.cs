Console.Write("Введите a: ");
int a = Convert.ToInt32(Console.ReadLine());

Console.Write("Введите b: ");
int b = Convert.ToInt32(Console.ReadLine());

double result = 3 * Math.Pow(a + b, 3) + 275 * Math.Pow(b, 2) - 127 * a - 41;

Console.WriteLine($"Значение функции: {result}");