namespace CrmApp.Models;

public class PremiumCustomer : Customer
{
    public override bool TryArchive() => false;
}
