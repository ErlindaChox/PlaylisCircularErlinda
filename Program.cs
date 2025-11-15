class Program
{
    static void Main(string[] args)
    {
        var playlist = new Playlist();

        var s1 = new Song
        {
            Title = "Never Give Up",
            Artist = "Sia",
            DurationInSeconds = 240
        };

        var s2 = new Song
        {
            Title = "The Greatest",
            Artist = "Sia",
            DurationInSeconds = 225
        };

        var s3 = new Song
        {
            Title = "Radioactive",
            Artist = "Imagine Dragons",
            DurationInSeconds = 186
        };

        var s4 = new Song
        {
            Title = "Hoy es un buen día para empezar",
            Artist = "Ricardo Arjona",
            DurationInSeconds = 260
        };

        playlist.AddLast(s1);
        playlist.AddLast(s2);
        playlist.AddLast(s3);
        playlist.AddLast(s4);

        Console.WriteLine("Orden original:");
        Console.WriteLine(playlist.ExportTitlesToJson());

        Console.WriteLine("\nNext:");
        Console.WriteLine(playlist.Next()?.Title);
        Console.WriteLine(playlist.Next()?.Title);

        Console.WriteLine("\nPrev:");
        Console.WriteLine(playlist.Prev()?.Title);

        Console.WriteLine("\nShuffle:");
        playlist.Shuffle(42);
        Console.WriteLine(playlist.ExportTitlesToJson());

        Console.WriteLine("\nRemove:");
        playlist.RemoveById(s2.Id);
        Console.WriteLine(playlist.ExportTitlesToJson());
    }
}
