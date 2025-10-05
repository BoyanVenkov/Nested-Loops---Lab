int input = int.Parse(Console.ReadLine());

for (int i = 1; i <= 9; i++)
{
    if (input % i == 0)
    {
        for (int j = 1; j <= 9; j++)
        {
            if (input % j == 0)
            {
                for (int k = 1; k <= 9; k++)
                {
                    if (input % k == 0)
                    {
                        for (int l = 1; l <= 9; l++)
                        {
                            if (input % l == 0)
                            {
                                Console.Write($"{i}{j}{k}{l} ");
                            }
                        }
                    }
                }
            }
        }
    }
}