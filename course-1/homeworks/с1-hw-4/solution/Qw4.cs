//Console.WriteLine("Введите пароль");
//int num = int.Parse (Console.ReadLine ());
string pas = "1234";
int att = 3;
bool stop = false;

for (int i = 1; i <= att; i++)
{
    Console.WriteLine($"Попытка {i} из {att}.Введите пароль: " );
    string input = Console.ReadLine();

    if (input == pas)
    {
        Console.WriteLine("Доступ разрешён: ");
        stop = true;
        break;
    }

    else
    {
        Console.WriteLine($"Неверно, осталось попыток { att - i} : ");
    }
}

 if (!stop)
 {
     Console.WriteLine("Доступ ЗАБЛОКИРОВАН");
 }