using System.ComponentModel;

int eggsPlayerOne = int.Parse(Console.ReadLine());
int eggsPlayerTwo = int.Parse(Console.ReadLine());

string input = Console.ReadLine();

while(input != "End")
{
    string battleResul = input;
    if(battleResul == "one")
    {
        eggsPlayerTwo--;
    }
    else if (battleResul == "two")
    {
        eggsPlayerOne--;
    }
    if(eggsPlayerOne == 0)
    {
        Console.WriteLine($"Player one is out of eggs.Player two has {eggsPlayerTwo} eggs left.");
        return;
    }
    if (eggsPlayerTwo == 0)
    {
        Console.WriteLine($"Player two is out of eggs.Player one has {eggsPlayerOne} eggs left.");
        return;
    }
    input = Console.ReadLine();

}
Console.WriteLine($"Player one has eggs {eggsPlayerOne} eggs left.");
Console.WriteLine($"Player two has eggs {eggsPlayerTwo} eggs left.");

