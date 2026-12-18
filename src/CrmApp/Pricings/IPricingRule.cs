namespace CrmApp.Pricing.Pricings;

public interface IPricingRule
{
    string CustomerType { get; }
    double Calculate(double price);
}
