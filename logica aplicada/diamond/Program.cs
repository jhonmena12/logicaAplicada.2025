using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the size of the rhombus: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
        {
            Console.WriteLine("Please enter a positive integer.");
            return;
        }

        int mid = n / 2; // center column index

        for (int r = 0; r < n; r++)
        {
            int offset = Math.Abs(mid - r);
            int left = offset;
            int right = n - 1 - offset;

            for (int c = 0; c < n; c++)
            {
                if (c == left || c == right)
                    Console.Write("#");
                else
                    Console.Write(" ");
            }
            Console.WriteLine();
        }
    }
}
