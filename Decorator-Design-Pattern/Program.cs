using Decorator_Design_Pattern.Component;
using Decorator_Design_Pattern.ConcretecComponent;
using Decorator_Design_Pattern.Decorator;



IceCream Order = new BasicIceCream();

Console.WriteLine("Do you want to add sprinkles? (y/n)");
if (Console.ReadLine() == "y")
{
    Order = new Sprinkles(Order);
}

Console.WriteLine("Do you want to add chocolate chips? (y/n)");
if (Console.ReadLine() == "y")
{
    Order = new ChocolateChips(Order);
}

Console.WriteLine("Do you want to add fruit mix? (y/n)");
if (Console.ReadLine() == "y")
{
    Order = new FruiteMix(Order);
}

Console.WriteLine(Order);