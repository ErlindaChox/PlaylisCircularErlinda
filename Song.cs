using System;

public class Song
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; }
    public string Artist { get; set; }
    public int DurationInSeconds { get; set; }
}

