int num1 = int.Parse(Console.ReadLine());
int num2 = int.Parse(Console.ReadLine());

int evenSum = 0;
int oddSum = 0;

for (int i = num1; i <= num2; i++)
{
    string currentNum = i.ToString();

    for (int j = 0; j < currentNum.Length; j++)
    {
        if (j % 2 == 0)
        {
            evenSum += currentNum[j];
        }
        else if (j % 2 == 1)
        {
            oddSum += currentNum[j];

        }

    }
    if (evenSum == oddSum)
    {
        Console.Write($"{i} ");
    }

    evenSum = 0;
    oddSum = 0;



}