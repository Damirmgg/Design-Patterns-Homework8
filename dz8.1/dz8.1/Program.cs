using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface IBeverage
{
    double GetCost();
    string GetDescription();
}
public class Espresso : IBeverage
{
    public double GetCost()
    {
        return 3;
    }
    public string GetDescription()
    {
        return "Espresso";
    }
}
public class Latte : IBeverage
{
    public double GetCost()
    {
        return 4;
    }
    public string GetDescription()
    {
        return "Latte";
    }

}
public abstract class BeverageDecorator : IBeverage
{
    protected IBeverage _beverage;
    public BeverageDecorator(IBeverage beverage)
    {
        _beverage = beverage;
    }
    public virtual double GetCost()
    {
        return _beverage.GetCost();
    }
    public virtual string GetDescription()
    {
        return _beverage.GetDescription();
    }
}
public class MilkDecorator : BeverageDecorator
{
    public MilkDecorator(IBeverage beverage) : base(beverage)
    {
    }
    public override double GetCost()
    {
        return base.GetCost() + 0.2;
    }
    public override string GetDescription()
    {
        return base.GetDescription() + ", Milk";
    }
}
public class SugarDecorator : BeverageDecorator
{
    public SugarDecorator(IBeverage beverage) : base(beverage)
    {
    }
    public override double GetCost()
    {
        return base.GetCost() + 0.1;
    }
    public override string GetDescription()
    {
        return base.GetDescription() + ", Sugar";
    }
}
public class WhippedCreamDecorator : BeverageDecorator
{
    public WhippedCreamDecorator(IBeverage beverage) : base(beverage)
    {
    }
    public override double GetCost()
    {
        return base.GetCost() + 0.3;
    }
    public override string GetDescription()
    {
        return base.GetDescription() + ", Whipped Cream";
    }
}
class Program
{
    static void Main(string[] args)
    {
        IBeverage coffee1 = new Espresso();
        coffee1 = new MilkDecorator(coffee1);
        coffee1 = new SugarDecorator(coffee1);

        IBeverage coffee2 = new Latte();
        coffee2 = new WhippedCreamDecorator(coffee2);
        Console.WriteLine($"{coffee1.GetDescription()} || Cost: ${coffee1.GetCost()}");
        Console.WriteLine($"{coffee2.GetDescription()} || Cost: ${coffee2.GetCost()}");
    }

}