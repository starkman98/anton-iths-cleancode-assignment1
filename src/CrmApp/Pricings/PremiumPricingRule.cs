namespace CrmApp.Pricing.Pricings;

public class PremiumPricingRule : IPricingRule
{
    private const double _discount = 0.1;
    public string CustomerType => "Premium";

    public double Calculate(double price)
        => (price - price * _discount) * PricingRates.VatMultiplier;
}
