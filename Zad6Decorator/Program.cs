 ICoffee coffee = new SimpleCoffee();
        Console.WriteLine($"{coffee.GetDescription()} kosztuje {coffee.GetCost()} zł");

        coffee = new MilkDecorator(coffee);
        Console.WriteLine($"{coffee.GetDescription()} kosztuje {coffee.GetCost()} zł");

        coffee = new SugarDecorator(coffee);
        Console.WriteLine($"{coffee.GetDescription()} kosztuje {coffee.GetCost()} zł");