double  budget = double .Parse(Console.ReadLine());
int nights = int.Parse(Console.ReadLine());
double pricePerNight = double.Parse(Console.ReadLine());
double extraExpensess = double.Parse(Console.ReadLine());

if(nights > 7)
{
    pricePerNight *= 0.95;
}
double pricePerAllNights = nights * pricePerNight;
double expensess = (extraExpensess / 100) * budget;
double total = pricePerAllNights + expensess;

double diff = Math.Abs(budget - total);
if(budget >= total )
{
    Console.WriteLine($"Ivanovi well be left  whit {diff:F2} leva after vacantion.");
}
else
{
    Console.WriteLine($"{diff:F2} leva needed.");
}