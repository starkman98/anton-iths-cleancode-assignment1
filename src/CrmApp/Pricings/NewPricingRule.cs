namespace CrmApp.Pricings;

public class NewPricingRule : IPricingRule
{
    private const double _discount = 0.15;
    public string CustomerType => "New";

    public double Calculate(double price)
        => price * PricingRates.VatMultiplier * (1 - _discount);
}
