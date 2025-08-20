using System;

class Program
{
    static void Main(string[] args)
    {
        // Bước 1: Nhập số lượng số nguyên tố cần in ra
        Console.Write("Enter the number of primes to display: ");
        int numbers = Convert.ToInt32(Console.ReadLine());

        // Bước 2: count = 0
        int count = 0;

        // Bước 3: N = 2 (số nhỏ nhất để bắt đầu kiểm tra nguyên tố)
        int N = 2;

        Console.WriteLine($"{numbers} prime numbers are: ");

        // Bước 4: Lặp cho đến khi đủ số lượng nguyên tố
        while (count < numbers)
        {
            if (IsPrime(N))
            {
                Console.Write(N + " ");
                count++;
            }
            N++;
        }
    }

    // Hàm kiểm tra số nguyên tố
    static bool IsPrime(int n)
    {
        if (n < 2) return false;

        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0) return false;
        }
        return true;
    }
}
