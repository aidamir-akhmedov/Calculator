using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Введите чет либо exit: ");
            string input = Console.ReadLine();

            if (input.ToLower() == "exit")
                break;

            string[] parts = input.Split(' ');

            if (parts.Length != 3)
            {
                Console.WriteLine("Ошибка");
                continue;
            }

            double a = Convert.ToDouble(parts[0]);
            string op = parts[1];
            double b = Convert.ToDouble(parts[2]);
            double result = 0;

            if (op == "+") result = a + b;
            else if (op == "-") result = a - b;
            else if (op == "*") result = a * b;
            else if (op == "/") result = a / b;
            else
            {
                Console.WriteLine("Нет");
                continue;
            }

            Console.WriteLine($"= {result}\n");
        }
    }
}