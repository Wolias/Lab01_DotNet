Console.Write("Монитор: ");
int monitor = Convert.ToInt32(Console.ReadLine());

Console.Write("Системный блок: ");
int systemUnit = Convert.ToInt32(Console.ReadLine());

Console.Write("Клавиатура: ");
int keyboard = Convert.ToInt32(Console.ReadLine());

Console.Write("Мышь: ");
int mouse = Convert.ToInt32(Console.ReadLine());

int onePc = monitor + systemUnit + keyboard + mouse;
int threePcs = onePc * 3;

Console.WriteLine($"Стоимость трёх компьютеров: {threePcs}");