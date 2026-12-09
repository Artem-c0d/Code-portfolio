public class Devise
{
    public string Name { get; set; }

    public void TurnOn()
    {
        Console.WriteLine("Устройство включено");
    }
}
public class Kettle : Devise
{
    public void Boil()
    {
        Console.WriteLine("Чайник кипятит воду");
    }
}
public class Toaster : Devise
{
    public void Toast()
    {
        Console.WriteLine("Тостер поджаривает хлеб");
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
    }
}