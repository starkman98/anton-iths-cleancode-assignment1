namespace CrmApp.Models;

public class PremiumCustomer : Customer
{
    public override void Archive()
    {
        throw new NotSupportedException("Premiumkunder kan inte arkiveras");
    }
}
