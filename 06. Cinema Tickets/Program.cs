string filmName = Console.ReadLine();
int totalFreeSpace = int.Parse(Console.ReadLine());

int totalTickets = 0;
int studentTickets = 0;
int standardTicket = 0;
int kidsTicket = 0;

while (filmName != "Finish")
{
    int filmTickets = 0;

    for (int i = 1; i <= totalFreeSpace; i++)
    {
        string ticketType = Console.ReadLine();

        if (ticketType == "End")
        {
            break;
        }

        if (ticketType == "student")
        {
            studentTickets++;
        }
        else if (ticketType == "standard")
        {
            standardTicket++;
        }
        else if (ticketType == "kid")
        {
            kidsTicket++;
        }

        totalTickets++;
        filmTickets++;
    }

    Console.WriteLine($"{filmName} - {(filmTickets / (double)totalFreeSpace) * 100.0:f2}% full.");

    filmName = Console.ReadLine();
    if (filmName != "Finish")
    {
        totalFreeSpace = int.Parse(Console.ReadLine());
    }
}

Console.WriteLine($"Total tickets: {totalTickets}");
Console.WriteLine($"{(studentTickets / (double)totalTickets) * 100.0:f2}% student tickets.");
Console.WriteLine($"{(standardTicket / (double)totalTickets) * 100.0:f2}% standard tickets.");
Console.WriteLine($"{(kidsTicket / (double)totalTickets) * 100.0:f2}% kids tickets.");