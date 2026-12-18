namespace CrmApp.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Company { get; set; } = "";
    public string Type { get; set; } = "Standard";
    public string Status { get; set; } = "Lead";
    public double DealValue { get; set; }

    public virtual bool TryArchive()
    {
        Status = "Arkiverad";
        return true;
    }
}
