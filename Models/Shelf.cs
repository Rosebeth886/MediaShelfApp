namespace MediaShelfApp.Models;

public class Shelf
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<MediaEntry> Entries { get; set; } = new();
}