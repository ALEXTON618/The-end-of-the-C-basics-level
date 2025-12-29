int days = int.Parse(Console.ReadLine());
double totalAmountOfFood = double.Parse(Console.ReadLine());

double totalBiscuitAmount = 0;
double totalDogEatenAmount = 0;
double totalCatEatenAmount = 0;
double totalEatenAmount = 0;
for (int i = 1; i <= days;i++)
{
    double dogFoodAmount = double.Parse(Console.ReadLine());
    double catFoodAmount = double.Parse(Console.ReadLine());

    double dailyFoodAmount = dogFoodAmount + catFoodAmount;
    double biscuitAmount = dailyFoodAmount * 0.1;
    if( i % 3 == 0)
    {
        totalBiscuitAmount += biscuitAmount;
    }
    totalDogEatenAmount += dogFoodAmount;
    totalCatEatenAmount += catFoodAmount;
    totalEatenAmount += dailyFoodAmount;
}
Console.WriteLine($"Total eaten biscuets :{Math.Ceiling(totalBiscuitAmount)}gr.");
Console.WriteLine($"{totalEatenAmount / totalAmountOfFood * 100:F2} % of the food has been eaten");
Console.WriteLine($"{totalDogEatenAmount / totalEatenAmount * 100:F2} % eaten from the dog");
Console.WriteLine($"{totalCatEatenAmount / totalEatenAmount * 100:F2} % eaten from the cat");