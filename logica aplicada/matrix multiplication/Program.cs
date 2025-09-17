using System;

class Program
{
    static void Main()
    {
        // Ask for dimensions
        Console.Write("Enter the value of m: ");
        int m = int.Parse(Console.ReadLine());
        Console.Write("Enter the value of n: ");
        int n = int.Parse(Console.ReadLine());
        Console.Write("Enter the value of p: ");
        int p = int.Parse(Console.ReadLine());

        // Declare matrices
        int[,] A = new int[m, n];
        int[,] B = new int[n, p];
        int[,] C = new int[m, p];

        // Fill matrix A with formula: A[i][j] = (i+1) * j
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                A[i, j] = (i + 1) * j;
            }
        }

        // Fill matrix B with formula: B[i][j] = (j+1) * i
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < p; j++)
            {
                B[i, j] = (j + 1) * i;
            }
        }

        // Matrix multiplication: C = A x B
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < p; j++)
            {
                int sum = 0;
                for (int k = 0; k < n; k++)
                {
                    sum += A[i, k] * B[k, j];
                }
                C[i, j] = sum;
            }
        }

        // Show matrix A
        Console.WriteLine("\n*** A ***");
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(A[i, j] + " ");
            }
            Console.WriteLine();
        }

        // Show matrix B
        Console.WriteLine("\n*** B ***");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < p; j++)
            {
                Console.Write(B[i, j] + " ");
            }
            Console.WriteLine();
        }

        // Show matrix C
        Console.WriteLine("\n*** C ***");
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < p; j++)
            {
                Console.Write(C[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}
