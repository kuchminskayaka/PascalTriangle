using System;
namespace PascalTriangle
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите количество строк треугольника Паскаля n (>0): ");

        // Пытаемся прочитать число (пытаемся преобразовать ввод в число)
        bool isNumber = int.TryParse(Console.ReadLine(), out int n);

        // Проверяем, что число корректное (Если пользователь ввёл что-то не то (не число или число ≤ 0),то мы сообщаем об ошибке)
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
        {
            Console.WriteLine("Ошибка: нужно ввести целое число больше 0!");
            return;
        }

        // Генерация треугольника
        int[][] triangle = PascalTriangle.Generate(n);

        // Печать на экран
        PascalTriangle.Print(triangle);
    }
}