namespace CrmApp.Pricings;

public interface IPricingRule
{
    string CustomerType { get; }
    double Calculate(double price);
}
