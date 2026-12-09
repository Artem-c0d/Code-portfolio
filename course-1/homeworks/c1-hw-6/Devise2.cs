public class Devise
{
    public string Name { get; set; }

    public void TurnOn()
    {
        Console.WriteLine("Устройство включено");
    }

    public virtual void Beep()
    {
        Console.WriteLine("Устройство подаёт сигнал.");
    }
}
public class Kettle : Devise
{
    public void Boil()
    {
        Console.WriteLine("Чайник кипятит воду");
    }

    public override void Beep()
    {
        Console.WriteLine("Чайник пикнул: пи-пи!");
    }
}
public class Toaster : Devise
{
    public void Toast()
    {
        Console.WriteLine("Тостер поджаривает хлеб");
    }

    public override void Beep()
    {
        Console.WriteLine("Тостер пикнул: Динь!");
    }
}
class Pro
{
    static void Main()
    {
        var kettle = new Kettle();
        kettle.Name = "Redmond";
        kettle.TurnOn();
        kettle.Boil();

        var toaster = new Toaster();
        toaster.Name = "Philips";
        toaster.TurnOn();
        toaster.Toast();

        var k = new Kettle();
        var t = new Toaster();

        k.Beep();
        t.Beep();
    }
}