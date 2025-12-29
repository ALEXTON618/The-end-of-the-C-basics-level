double budget = double.Parse(Console.ReadLine());
int nights = int.Parse(Console.ReadLine());
double pricePerNight = double.Parse(Console.ReadLine());
int percentageOfExtraCosts = int.Parse(Console.ReadLine());

if(nights > 7)
{
    pricePerNight *= 0.95;
}
double costOfVacantion = nights * pricePerNight;
double extraExpenses = budget * percentageOfExtraCosts / 100;
costOfVacantion += extraExpenses;

if(budget >= costOfVacantion)
{
    Console.WriteLine($"Ivanovi will be left with {budget - costOfVacantion:F2} leva after vacantion");
}
else
{
    Console.WriteLine($"{costOfVacantion - budget:F2} leva needed");
}    