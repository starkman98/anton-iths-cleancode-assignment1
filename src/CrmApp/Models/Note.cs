namespace CrmApp.Models;

public class Note
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Text { get; set; } = "";
    public DateTime Due { get; set; }
    public bool Done { get; set; }
}
