int jury = int.Parse(Console.ReadLine());

string presentation = "";
double presentationAverage = 0;
int count = 0;
double totalAverage = 0;


while (presentation != "Finish")
{
    presentation = Console.ReadLine();
    if (presentation == "Finish")
    {
        Console.WriteLine($"Student's final assessment is { totalAverage/ count:f2}.");
        return;
    }
    for (int i = 1; i <= jury; i++)
    {
        double grade = double.Parse(Console.ReadLine());
        presentationAverage += grade;
        count++;
        totalAverage += grade;
       
        if (i == jury)
        {

            Console.WriteLine($"{presentation} - {presentationAverage / jury:f2}.");
        }
         
    }
    presentationAverage = 0;
}