
int[] grades = { 2, 5, 4, 3, 3, 5, 2 };

double sum = 0;
for (int i = 0; i < grades.Length; i++)
{
    sum += grades[i];

}

Console.WriteLine("Среднее: " + sum / grades.Length);

int fif = 0;
int tw = 0;

for (int i = 0; i < grades.Length; i++)
{
    sum = sum + grades[i];
    if (grades[i] == 5) fif = fif + 1;
    if (grades[i] == 2) tw = tw + 1;

}

Console.WriteLine("Пятёрки: " + fif);

Console.WriteLine("Двойки: " + tw);