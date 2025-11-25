using System;

class Program
{
    // Універсальний делегат Func<double, double, double>

    static double Add(double a, double b) => a + b;
    static double Sub(double a, double b) => a - b;
    static double Mul(double a, double b) => a * b;
    static double Div(double a, double b) => b != 0 ? a / b : double.NaN;

    static void Main()
    {
        Console.Write("Введіть перше число: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Введіть друге число: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Операція (+,-,*,/): ");
        char op = Console.ReadKey().KeyChar;
        Console.WriteLine();

        Func<double, double, double> operation;

        switch (op)
        {
            case '+': operation = Add; break;
            case '-': operation = Sub; break;
            case '*': operation = Mul; break;
            case '/': operation = Div; break;
            default:
                Console.WriteLine("Невідома операція!");
                return;
        }

        double result = operation(a, b);

        Console.WriteLine($"Результат: {result}");
    }
}

