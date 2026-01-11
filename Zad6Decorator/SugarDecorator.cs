public class SugarDecorator : CoffeeDecorator
{
    public SugarDecorator(ICoffee coffee) : base(coffee) { }

    public override string GetDescription() => _coffee.GetDescription() + ", cukier";
    public override double GetCost() => _coffee.GetCost() + 1.0;
}