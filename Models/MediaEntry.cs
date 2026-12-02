namespace MediaShelfApp.Models;

public class MediaEntry
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Year { get; set; }
    public string Status { get; set; } = "Backlog";
    public int Rating { get; set; }
    public int ShelfId { get; set; }
    public Shelf? Shelf { get; set; }
}