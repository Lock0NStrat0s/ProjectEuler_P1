namespace P1;

class Program
{
    static void Main(string[] args)
    {
        int n = 1000;
        int sum = 0;

        for (int i = 1; i < n; i++)
        {
            if (i % 3 == 0 || i % 5 == 0)
            {
                sum += i;
            }
        }

        Console.WriteLine($"The sum is {sum}");
    }
}