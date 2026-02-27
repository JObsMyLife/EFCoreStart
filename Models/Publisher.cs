namespace LibrarySystem.Models;

public class Publisher
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public DateTime? EstablishedYear { get; set; }
    public ICollection<Book> Books { get; set; }
}