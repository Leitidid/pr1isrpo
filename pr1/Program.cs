using System;
using System.Numerics;
class programm
{
    static void Main()
    {
        Console.Write("ввведите размер мартрицы");
        if (!int.TryParse(Console.ReadLine(), out int n )|| n <= 0)
        {
            Console.WriteLine("неккоректный ввод данных");
            return;
        }
        double[,] mat = new double[n, n];
        Random rnd = new Random();
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                mat[i, j] = Math.Round(rnd.NextDouble() * 10, 2);
            }
        }
        Console.WriteLine("матрица");
        PrintMat(mat, n);
        double[,] trans = Transp(mat, n);
        Console.WriteLine("транспортированная матрица");
            PrintMat(trans, n);
        Console.ReadKey();
    }
    static void PrintMat(double[,] mat, int n)
    {
        for (int i=0;i<n; i++)
        {
            for(int j=0;j<n;j++)
            {
                Console.Write(mat[i,j]); Console.Write(" ");
            }
            Console.WriteLine();
        }
    }
    static double[,] Transp(double[,] mat,int n)
    {
        double[,] res = new double[n, n];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                res[j, i] = mat[i, j];
            }
        }
        return res;
    }
}
