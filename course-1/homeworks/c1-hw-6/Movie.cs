public class Movie
{
    public string Title { get; set; }
    public string Genre { get; set; }
    public double Rating { get; set; }

    public Movie() : this("Без названия", "Неизвестен", 0) { }
    public Movie(string title) : this(title, "Неизвестен", 0) { }
    public Movie(string title, string genre, double rating)
    {
        Title = title;
        Genre = genre;
        Rating = rating;
    }
    public void Printinfo()
    {
        Console.WriteLine($"Название: {Title}, Жанр: {Genre}, Рейтинг: {Rating}");
    }
}

class Pro
{
    static void Main()
    {
        var m1 = new Movie();
        var m2 = new Movie("Матрица");
        var m3 = new Movie("Начало", "Фантастика", 9);

        m1.Printinfo();
        m2.Printinfo();
        m3.Printinfo();
    }
}