using CrmApp.Models;
using CrmApp.Pricings;

namespace CrmApp.Tests;

public class PricingTests
{
    private readonly Pricing _pricing = new(
    [
        new StandardPricingRule(),
        new PremiumPricingRule(),
        new VipPricingRule(),
        new NewPricingRule()
    ]);

    [Fact]
    public void Standard_customer_pays_price_plus_vat()
    {
        var customer = new Customer { Type = "Standard" };

        var result = _pricing.Calc(customer, 100);

        Assert.Equal(125, result);
    }

    [Fact]
    public void Premium_customer_gets_ten_percent_off_before_vat()
    {
        var customer = new Customer { Type = "Premium" };

        var result = _pricing.Calc(customer, 100);

        Assert.Equal(112.5, result);
    }

    [Fact]
    public void Vip_customer_pays_105_for_a_price_of_100()
    {
        var customer = new Customer { Type = "VIP" };

        var result = _pricing.Calc(customer, 100);

        Assert.Equal(105, result);
    }

    [Fact]
    public void New_customer_gets_15_percent_of_total_after_vat()
    {
        var customer = new Customer { Type = "New" };

        var result = _pricing.Calc(customer, 100);

        Assert.Equal(106.25, result);
    }

    [Fact]
    public void Unknown_customer_gets_standard_pricing()
    {
        var customer = new Customer { Type = "Unknown" };

        var result = _pricing.Calc(customer, 100);

        Assert.Equal(125, result);
    }
}
