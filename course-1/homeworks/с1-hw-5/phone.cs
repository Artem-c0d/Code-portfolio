


class Phone

{
    public string Model { get; set; }
    public int Battery { get; set; }

    public void Charge(int amount)
    {
        Battery += amount;
        if (Battery < 100)
        {
            Battery = 100;
        }
    }

    public void Use(int amount)
    {
        Battery -= amount;
        if (Battery < 0)
        {
            Battery = 0;
        }
    }
}

class pm
{
    static void Main()
    {
        var phone = new Phone { Model = "Sumsung" };
        phone.Charge(30);
        Console.WriteLine($"Заряд: {phone.Battery}%");

        phone.Use(15);
        Console.WriteLine($"Заряд: {phone.Battery}%");

    }
}    

