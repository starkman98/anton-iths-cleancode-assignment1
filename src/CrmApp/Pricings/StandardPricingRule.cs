namespace CrmApp.Pricing.Pricings;

public class StandardPricingRule : IPricingRule
{
    public string CustomerType => "Standard";

    public double Calculate(double price)
        => price * PricingRates.VatMultiplier;
}
