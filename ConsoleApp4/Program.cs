using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Одновимірні масиви
            int[] arr = { 3, -2, 7, 4, -5, 7, 4, -2, 3 };

            Console.WriteLine("Одновимірні масиви:\n");
            Console.WriteLine("Масив: " + string.Join(", ", arr));

            //Середнє арифметичне
            double average = CalculateAverage(arr);
            Console.WriteLine($"1) Середнє арифметичне: {average:F2}");

            //Перевірка на паліндром
            bool palindrome = IsPalindrome(arr);
            Console.WriteLine($"2) Масив паліндром: {palindrome}");

            // Вивести парні числа
            Console.Write("3) Парні числа: ");
            foreach (int num in arr)
                if (num % 2 == 0)
                    Console.Write(num + " ");
            Console.WriteLine();

            //Сума додатних елементів
            int posSum = SumOfPositive(arr);
            Console.WriteLine($"4) Сума додатних: {posSum}");

            // Пошук індексу елемента
            Console.Write("5) Введіть число для пошуку: ");
            int x = int.Parse(Console.ReadLine());
            int index = FindIndex(arr, x);
            if (index != -1)
                Console.WriteLine($"Індекс елемента {x}: {index}");
            else
                Console.WriteLine("Такого елемента немає");

            //Добуток від’ємних елементів
            int negProduct = ProductOfNegatives(arr);
            Console.WriteLine($"6) Добуток від’ємних елементів: {negProduct}");

            //Багатовимірні масиви
            Console.WriteLine("\nБагатовимірні масиви:\n");

            int[,] matrix =
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };

            PrintMatrix(matrix);

            //Сума по головній діагоналі
            int diagSum = DiagonalSum(matrix);
            Console.WriteLine($"\n1) Сума по головній діагоналі: {diagSum}");

            //Добуток елементів певного стовпця
            Console.Write("2) Введіть номер стовпця (0–2): ");
            int col = int.Parse(Console.ReadLine());
            int colProd = ColumnProduct(matrix, col);
            Console.WriteLine($"Добуток елементів у стовпці {col}: {colProd}");

            //Поворот матриці на 90 градусів проти годинникової
            Console.WriteLine("\n3) Матриця після повороту на 90°:");
            int[,] rotated = RotateMatrix90CCW(matrix);
            PrintMatrix(rotated);
        }

        static double CalculateAverage(int[] arr)
        {
            double sum = 0;
            foreach (int i in arr)
                sum += i;
            return sum / arr.Length;
        }

        static bool IsPalindrome(int[] arr)
        {
            for (int i = 0; i < arr.Length / 2; i++)
                if (arr[i] != arr[arr.Length - 1 - i])
                    return false;
            return true;
        }

        static int SumOfPositive(int[] arr)
        {
            int sum = 0;
            foreach (int i in arr)
                if (i > 0)
                    sum += i;
            return sum;
        }

        static int FindIndex(int[] arr, int num)
        {
            for (int i = 0; i < arr.Length; i++)
                if (arr[i] == num)
                    return i;
            return -1;
        }

        static int ProductOfNegatives(int[] arr)
        {
            int product = 1;
            bool found = false;
            foreach (int i in arr)
            {
                if (i < 0)
                {
                    product *= i;
                    found = true;
                }
            }
            return found ? product : 0;
        }

        static int DiagonalSum(int[,] matrix)
        {
            int sum = 0;
            for (int i = 0; i < matrix.GetLength(0); i++)
                sum += matrix[i, i];
            return sum;
        }

        static int ColumnProduct(int[,] matrix, int column)
        {
            int prod = 1;
            for (int i = 0; i < matrix.GetLength(0); i++)
                prod *= matrix[i, column];
            return prod;
        }

        static int[,] RotateMatrix90CCW(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int[,] rotated = new int[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    rotated[n - j - 1, i] = matrix[i, j];
            return rotated;
        }

        static void PrintMatrix(int[,] matrix)
        {
            Console.WriteLine("Матриця:");
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                    Console.Write(matrix[i, j] + "\t");
                Console.WriteLine();
            }
        }
    }
}

