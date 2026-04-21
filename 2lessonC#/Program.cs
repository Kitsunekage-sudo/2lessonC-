using System;

class Program
{
    static void Main()
    {
        int[] A = new int[5];
        double[,] B = new double[3, 4];
        Random rand = new Random();

        // Ввід масиву A
        Console.WriteLine("Введіть 5 цілих чисел для масиву A:");
        for (int i = 0; i < A.Length; i++)
        {
            A[i] = int.Parse(Console.ReadLine());
        }

        // Заповнення масиву B випадковими числами
        for (int i = 0; i < B.GetLength(0); i++)
        {
            for (int j = 0; j < B.GetLength(1); j++)
            {
                B[i, j] = rand.NextDouble() * 100; // дробові числа
            }
        }

        // Вивід A
        Console.WriteLine("\nМасив A:");
        foreach (var item in A)
        {
            Console.Write(item + " ");
        }

        // Вивід B
        Console.WriteLine("\n\nМасив B:");
        for (int i = 0; i < B.GetLength(0); i++)
        {
            for (int j = 0; j < B.GetLength(1); j++)
            {
                Console.Write($"{B[i, j]:F2}\t");
            }
            Console.WriteLine();
        }

        // Обчислення
        double max = double.MinValue;
        double min = double.MaxValue;
        double sum = 0;
        double product = 1;

        int sumEvenA = 0;
        double sumOddColumnsB = 0;

        // Обробка A
        foreach (var item in A)
        {
            if (item > max) max = item;
            if (item < min) min = item;

            sum += item;
            product *= item;

            if (item % 2 == 0)
                sumEvenA += item;
        }

        // Обробка B
        for (int i = 0; i < B.GetLength(0); i++)
        {
            for (int j = 0; j < B.GetLength(1); j++)
            {
                double val = B[i, j];

                if (val > max) max = val;
                if (val < min) min = val;

                sum += val;
                product *= val;

                // непарні стовпці (j = 0 → 1-й стовпець)
                if (j % 2 == 0)
                    sumOddColumnsB += val;
            }
        }

        Console.WriteLine($"\n\nМаксимум: {max}");
        Console.WriteLine($"Мінімум: {min}");
        Console.WriteLine($"Сума: {sum}");
        Console.WriteLine($"Добуток: {product}");
        Console.WriteLine($"Сума парних елементів A: {sumEvenA}");
        Console.WriteLine($"Сума непарних стовпців B: {sumOddColumnsB}");




    }
}

using System;

class Program
{
    static void Main()
    {
        int[,] array = new int[5, 5];
        Random rand = new Random();

        int min = int.MaxValue, max = int.MinValue;
        int minIndex = 0, maxIndex = 0;

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                array[i, j] = rand.Next(-100, 101);
                Console.Write($"{array[i, j],5}");
            }
            Console.WriteLine();
        }

        int index = 0;
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (array[i, j] < min)
                {
                    min = array[i, j];
                    minIndex = index;
                }

                if (array[i, j] > max)
                {
                    max = array[i, j];
                    maxIndex = index;
                }

                index++;
            }
        }

        int start = Math.Min(minIndex, maxIndex);
        int end = Math.Max(minIndex, maxIndex);

        int sum = 0;
        index = 0;

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (index > start && index < end)
                    sum += array[i, j];

                index++;
            }
        }

        Console.WriteLine($"\nСума між min і max: {sum}");
    }
}


using System;

class MatrixOperations
{
    static void Main()
    {
        int[,] A = {
            {1, 2},
            {3, 4}
        };

        int[,] B = {
            {5, 6},
            {7, 8}
        };

        int number = 2;

        Console.WriteLine("Множення матриці A на число:");
        PrintMatrix(MultiplyByNumber(A, number));

        Console.WriteLine("\nДодавання матриць A + B:");
        PrintMatrix(AddMatrices(A, B));

        Console.WriteLine("\nДобуток матриць A * B:");
        PrintMatrix(MultiplyMatrices(A, B));
    }

    static int[,] MultiplyByNumber(int[,] matrix, int num)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        int[,] result = new int[rows, cols];

        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                result[i, j] = matrix[i, j] * num;

        return result;
    }

    static int[,] AddMatrices(int[,] A, int[,] B)
    {
        int rows = A.GetLength(0);
        int cols = A.GetLength(1);
        int[,] result = new int[rows, cols];

        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                result[i, j] = A[i, j] + B[i, j];

        return result;
    }

    static int[,] MultiplyMatrices(int[,] A, int[,] B)
    {
        int rows = A.GetLength(0);
        int cols = B.GetLength(1);
        int n = A.GetLength(1);

        int[,] result = new int[rows, cols];

        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                for (int k = 0; k < n; k++)
                    result[i, j] += A[i, k] * B[k, j];

        return result;
    }

    static void PrintMatrix(int[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write($"{matrix[i, j],5}");
            }
            Console.WriteLine();
        }
    }
}