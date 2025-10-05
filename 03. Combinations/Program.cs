int input = int.Parse(Console.ReadLine());

int numCombo = 0;

for (int a = 0; a<=100; a++)
{
    for (int b = 0; b<=100; b++)
    {
        for (int c = 0; c <= 100; c++)
        {
            if (a + b + c == input)
            {
                numCombo++;
            }
        }

    }
}
Console.WriteLine(numCombo);