

Console.WriteLine("Введите выражение");
Console.WriteLine("Введите exit для выхода");

while (true)
{
    Console.WriteLine("Введите 1 число");
    string num2 = Console.ReadLine();
    if (num2 == "exit")
        break;
    double num = double.Parse(num2);

    Console.Write("Введите 2 число");
    string num1 = Console.ReadLine();
    if (num1 == "exit")
        break;
    double num3 = double.Parse(num1);

    Console.WriteLine("Введите операцию (+, -, /, *)");
    string opr = Console.ReadLine();

    double result = 0;
    if (opr == "+")
        result = Add(num, num3);

    if (opr == "-")
        result = Subtract(num, num3);

    if (opr == "*")
        result = Multiply(num, num3);

    if (opr == "/")
        result = Divide(num, num3);

    Console.WriteLine("Результат: " + result);
}

double Add(double num, double num3) => num + num3;
double Subtract(double num, double num3) => num - num3;
double Multiply(double num, double num3) => num * num3;
double Divide(double num, double num3)
{
    if (num3 == 0)
    {
        Console.WriteLine("Делить на 0 невозможно");
        return 0;
    }
    return num / num3;
}

