using System;


class Program
{
    static void Main()
    {
        Console.Write("Введите значение x: ");
        double x = Convert.ToDouble(Console.ReadLine());

        double result = CalculateFunction(x);
        Console.WriteLine($"f({x}) = {result}");
    }

    static double CalculateFunction(double x)
    {
        if (x < -2)
        {
            return 1 / x;
        }
        else if (x >= -2 && x <= 1)
        {
            return x * x;
        }
        else
        {
            return 3 * Math.Pow(x, 3) - x;
        }
    }
}