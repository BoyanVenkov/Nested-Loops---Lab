int startNum = int.Parse(Console.ReadLine());
int finishNum = int.Parse(Console.ReadLine());
int magickNum = int.Parse(Console.ReadLine());

int combinationNum = 0;

for (int i = startNum; i >= startNum & i <= finishNum; i ++)
{
    for (int j = startNum; j >= startNum & j <= finishNum;j++)
    {
        if (i <= finishNum & j <= finishNum)
        {
            combinationNum++;

            if (i + j == magickNum)
            {
                Console.WriteLine($"Combination N:{combinationNum} ({i} + {j} = {magickNum})");
                return;
            }
        }
    }
}

    Console.WriteLine($"{combinationNum} combinations - neither equals {magickNum}");

