namespace LibrarySystem.Models;

public class Book
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string AuthorName { get; set; }
    public string Isbn { get; set; }
    public decimal Price { get; set; }
    public Guid PublisherId { get; set; }
    public Publisher Publisher { get; set; }
}