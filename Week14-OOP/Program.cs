Dog goodBoy = new Dog("Good Boy");
Console.WriteLine($"Name: {goodBoy.Name}; Level of happinnes: {goodBoy.LevelOfHappinnes}");

while (goodBoy.LevelOfHappinnes < 5)
{
    goodBoy.Bark();
}

goodBoy.Wag();

class Dog
{
    public string Name;
    public int LevelOfHappinnes;

    public Dog(string name)
    {
        Name = name;
        LevelOfHappinnes = 0;
        Console.WriteLine($"{Name} is your friend now.");
    }

    public void Bark()
    {
        LevelOfHappinnes++;
        Console.WriteLine("Woof-woof!");
    }

    public void Wag()
    {
        Console.WriteLine($"{Name} starts wagging its tail.");
        Console.WriteLine("Whoosh-whoosh");
    }
}