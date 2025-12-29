using System.ComponentModel;

double budget = double.Parse(Console.ReadLine());
string destination = Console.ReadLine();
string season = Console.ReadLine();
int days = int.Parse(Console.ReadLine());

double costPerDay = 0;

switch(destination)
{
    case "Dubai":
       if(season == "Summer")
        {
            costPerDay = 40000;
        }
       else if(season == "Winter")
        {
            costPerDay = 45000;
        }
        break;
    case "Sofia":
        if (season == "Summer")
        {
            costPerDay = 12500;
        }
        else if (season == "Winter")
        {
            costPerDay = 17000;
        }
        break;
    case "London":
        {
            if (season == "Summer")
            {
                costPerDay = 20250;
            }
            else if (season == "Winter")
            {
                costPerDay = 24000;
            }
            break;
        }
}
double totalCost = days * costPerDay;

if (destination == "Dubai")
{
    totalCost *= 0.7;
}
else if (destination == "Sofia")
{
    totalCost *= 1.25;
}

double difference = budget - totalCost;

if(difference > 0)
{
    Console.WriteLine($"The bidget for the movie is enough ! We have {difference:F2} leva left ");
}
else
{
    Console.WriteLine($"The director needs {Math.Abs(difference):F2} leva more");
}