using System;
namespace PascalTriangle;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите количество строк треугольника Паскаля n (>0): ");

        // Trying to read a number (trying to convert input to a number)
        bool isNumber = int.TryParse(Console.ReadLine(), out int n);

        // Check that the number is correct (if the user entered something incorrect (not a number or a number ≤ 0), we report an error)
        if (!int.TryParse(Console.ReadLine(), out int i) || i <= 0)
        {
            Console.WriteLine("Ошибка: нужно ввести целое число больше 0!");
            return;
        }

        // Triangle generation
        int[][] triangle = PascalTriangle.Generate(n);

        // Print to screen
        PascalTriangle.Print(triangle);
    }
}