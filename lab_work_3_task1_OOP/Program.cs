using System;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("Виберіть джерело матриці:");
        Console.WriteLine("1 - Зчитати з файлу");
        Console.WriteLine("2 - Ввести з консолі");
        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();

        int[,] matrix;
        int M;

        if (choice == "1")
        {
            Console.Write("Введіть шлях до файлу: ");
            string filePath = Console.ReadLine();

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Файл {filePath} не знайдено!");
                return;
            }

            try
            {
                matrix = ReadMatrixFromFile(filePath, out M);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка при читанні файлу: " + ex.Message);
                return;
            }
        }
        else if (choice == "2")
        {
            M = ReadMatrixSize();
            matrix = ReadMatrixFromConsole(M);
        }
        else
        {
            Console.WriteLine("Невірний вибір!");
            return;
        }

        Console.WriteLine("Початкова матриця:");
        PrintMatrix(matrix, M);

        SwapUpperLower(matrix, M);

        Console.WriteLine("Матриця після обміну верхньої та нижньої частин:");
        PrintMatrix(matrix, M);
    }

  
    static int ReadMatrixSize()
    {
        Console.Write("Введіть розмір M матриці: ");
        return int.Parse(Console.ReadLine());
    }

    static int[,] ReadMatrixFromConsole(int M)
    {
        int[,] matrix = new int[M, M];
        Console.WriteLine("Введіть елементи матриці построково через пробіл:");
        for (int i = 0; i < M; i++)
        {
            string[] parts = Console.ReadLine().Split(' ');
            if (parts.Length != M)
            {
                Console.WriteLine($"Помилка: потрібно ввести {M} чисел у рядку {i + 1}");
                i--;
                continue;
            }
            for (int j = 0; j < M; j++)
            {
                matrix[i, j] = int.Parse(parts[j]);
            }
        }
        return matrix;
    }

    static int[,] ReadMatrixFromFile(string path, out int M)
    {
        string[] lines = File.ReadAllLines(path);
        M = int.Parse(lines[0]); 
        int[,] matrix = new int[M, M];

        for (int i = 0; i < M; i++)
        {
            string[] parts = lines[i + 1].Split(' ');
            if (parts.Length != M)
                throw new Exception($"Невірна кількість елементів у рядку {i + 1}");

            for (int j = 0; j < M; j++)
            {
                matrix[i, j] = int.Parse(parts[j]);
            }
        }

        return matrix;
    }

 
    static void PrintMatrix(int[,] matrix, int M)
    {
        for (int i = 0; i < M; i++)
        {
            for (int j = 0; j < M; j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

  
    static void SwapUpperLower(int[,] matrix, int M)
    {
        for (int i = 0; i < M / 2; i++) 
        {
            for (int j = i + 1; j < M - 1 - i; j++) 
            {
                int temp = matrix[i, j];
                matrix[i, j] = matrix[M - 1 - i, j]; 
                matrix[M - 1 - i, j] = temp;
            }
        }
    }
}
