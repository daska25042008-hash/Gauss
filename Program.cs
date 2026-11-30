using System;
using System.IO;
using System.Globalization;
class Program
{
    static void Main()
    {
        string fileName = "input/ex03.txt";
        if (!File.Exists(fileName))
        {
            Console.WriteLine("Файл не найден.");
            return;
        }
        string[] rows = File.ReadAllLines(fileName);
        int n = rows.Length;
        if (n == 0)
        {
            Console.WriteLine("Файл пуст.");
            return;
        }
        double[,] matrix = new double[n, n + 1];
        for (int i = 0; i < n; i++)
        {
            string[] values = rows[i].Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (values.Length != n + 1)
            {
                Console.WriteLine("Неверное количество чисел.");
                return;
            }
            for (int j = 0; j < n + 1; j++)
            {
                if (!double.TryParse(values[j], NumberStyles.Float, CultureInfo.InvariantCulture, out matrix[i, j]))
                {
                    Console.WriteLine("Ошибка при чтении числа.");
                    return;
                }
            }
        }
        double[,] originalMatrix = (double[,])matrix.Clone();
        Console.WriteLine("Исходная матрица:");
        PrintMatrix(matrix, n);
        int pivotCount = ForwardElimination(matrix, n);
        if (pivotCount < n)
        {
            bool hasNoSolution = false;
            for (int i = pivotCount; i < n; i++)
            {
                bool isZeroRow = true;
                for (int j = 0; j < n; j++)
                {
                    if (Math.Abs(matrix[i, j]) > 1e-10)
                        isZeroRow = false;
                }
                if (isZeroRow && Math.Abs(matrix[i, n]) > 1e-10)
                    hasNoSolution = true;
            }
            if (hasNoSolution)
                Console.WriteLine("Система не имеет решений.");
            else
                Console.WriteLine("Система имеет бесконечно много решений.");
            return;
        }
        double[] x = BackSubstitution(matrix, n);
        Console.WriteLine("Решение системы:");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"x{i + 1} = {x[i]:F4}");
        }
        CheckResidual(originalMatrix, x, n);
    }
    static int ForwardElimination(double[,] matrix, int n)
    {
        int pivotCount = 0;
        for (int k = 0; k < n; k++)
        {
            int bestRow = pivotCount;
            for (int i = pivotCount; i < n; i++)
            {
                if (Math.Abs(matrix[i, k]) > Math.Abs(matrix[bestRow, k]))
                    bestRow = i;
            }
            if (Math.Abs(matrix[bestRow, k]) < 1e-10)
                continue;
            if (bestRow != pivotCount)
            {
                for (int j = 0; j < n + 1; j++)
                {
                    double temp = matrix[pivotCount, j];
                    matrix[pivotCount, j] = matrix[bestRow, j];
                    matrix[bestRow, j] = temp;
                }
                Console.WriteLine("Перестановка строк:");
                PrintMatrix(matrix, n);
            }
            for (int i = pivotCount + 1; i < n; i++)
            {
                double multiplier = matrix[i, k] / matrix[pivotCount, k];
                for (int j = k; j < n + 1; j++)
                {
                    matrix[i, j] -= multiplier * matrix[pivotCount, j];
                }
                Console.WriteLine($"Обнуление элемента ({i + 1}, {k + 1}):");
                PrintMatrix(matrix, n);
            }
            pivotCount++;
        }
        Console.WriteLine("Матрица после прямого хода:");
        PrintMatrix(matrix, n);
        return pivotCount;
    }
    static double[] BackSubstitution(double[,] matrix, int n)
    {
        double[] x = new double[n];
        for (int i = n - 1; i >= 0; i--)
        {
            double result = matrix[i, n];
            for (int j = i + 1; j < n; j++)
            {
                result -= matrix[i, j] * x[j];
            }
            x[i] = result / matrix[i, i];
        }
        return x;
    }
    static void CheckResidual(double[,] matrix, double[] x, int n)
    {
        Console.WriteLine("Проверка невязки Ax - b:");
        for (int i = 0; i < n; i++)
        {
            double result = 0;
            for (int j = 0; j < n; j++)
            {
                result += matrix[i, j] * x[j];
            }
            double residual = result - matrix[i, n];
            Console.WriteLine($"r{i + 1} = {residual:F6}");
        }
    }
    static void PrintMatrix(double[,] matrix, int n)
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n + 1; j++)
            {
                Console.Write($"{matrix[i, j],10:F2}");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
}