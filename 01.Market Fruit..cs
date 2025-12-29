using System.Security.Cryptography;
using System.Transactions;

double strawberryPricePerKg = double.Parse(Console.ReadLine());

double bananaAmount = double.Parse(Console.ReadLine());
double orangeAmount = double.Parse(Console.ReadLine());
double raspberryAmount = double.Parse(Console.ReadLine());
double strawberryAmount = double.Parse(Console.ReadLine());

double raspberryPricePerKg = strawberryPricePerKg / 2;
double orangesPricePerKg = raspberryPricePerKg * 0.6;
double bananaPricePerKg = raspberryPricePerKg * 0.2;

double priceForStrowberry = strawberryAmount * strawberryPricePerKg;
double priceForRaspberry = raspberryAmount * raspberryPricePerKg;
double priceForOranges = orangeAmount * orangesPricePerKg;
double priceForBanana = bananaAmount * bananaPricePerKg;

double finalPrice = priceForStrowberry + priceForRaspberry + priceForOranges + priceForBanana;

Console.WriteLine($"{finalPrice:F2}");
