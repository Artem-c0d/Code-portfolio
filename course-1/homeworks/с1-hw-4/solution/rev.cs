Console.WriteLine("Прямой порядок: ");

int[] arr = { 5, 24, 33, 34, 50 };
for (int i = 0; i < arr.Length; i++)
{
    Console.WriteLine(arr[i] + "");
}
Console.WriteLine();


Console.WriteLine("обратный порядок: ");

int[] arr1 = { 5, 24, 33, 34, 50 };
for (int i = arr.Length - 1; i > -1; i--)
{
    Console.WriteLine(arr[i] + "");
}
Console.WriteLine();