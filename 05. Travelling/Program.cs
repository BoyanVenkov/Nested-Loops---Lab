string destination = Console.ReadLine();
double budget = double.Parse(Console.ReadLine());

double money = 0;
double savedMoney = 0;

while (destination != "End")
{
    money = double.Parse(Console.ReadLine());
    savedMoney += money;
    while (savedMoney < budget)
    {
        money = double.Parse(Console.ReadLine());
        savedMoney += money;

    }
    Console.WriteLine($"Going to {destination}!");
    destination = Console.ReadLine();
    if (destination == "End")
    {
        return;
    }
    budget = double.Parse(Console.ReadLine());
    money = 0;
    savedMoney = 0;

}