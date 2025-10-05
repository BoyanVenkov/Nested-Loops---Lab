using System.Diagnostics.Metrics;

string input = Console.ReadLine();

int primeSum = 0;
int nonPrimeSum = 0;


while (input != "stop")
{
    int num = int.Parse(input.ToString());
    if (num == 0)
    {
        primeSum += num;
        nonPrimeSum += num;
    }
     
    if (num < 0)
    {
        Console.WriteLine($"Number is negative.");
    }
    for (int i = 2; i <= num; i++)
    {
        if (num % i == 0 && i == num)
        {
                primeSum += num;
            break;
        }
        if (num % i == 0 && i != num)
        {
            nonPrimeSum += num;
            break;
        }
       


    }
   input = Console.ReadLine();
}
    Console.WriteLine($"Sum of all prime numbers is: {primeSum}");
    Console.WriteLine($"Sum of all non prime numbers is: {nonPrimeSum}");
