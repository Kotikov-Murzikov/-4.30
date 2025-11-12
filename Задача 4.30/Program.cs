
Console.Write("Введите трёхзначное число: ");
double m = Convert.ToDouble(Console.ReadLine());

double i;
i = m / 100;
double s = Math.Round(i, 0);
double o;
o = m / 10;
double f = Math.Round(o, 0) % 10;
double u;
u = m % 10;
double g = Math.Round(u, 0);

if (s == g)
{
    Console.WriteLine($"Палиндром получился.");
}
else
{
    Console.WriteLine($"Палиндром не получился.");
}