namespace CrmApp.Pricing.Pricings;

public class VipPricingRule : IPricingRule
{
    private const double _discount = 0.2;
    public string CustomerType => "VIP";

    public double Calculate(double price)
        => price * PricingRates.VatMultiplier - price * _discount;
}
