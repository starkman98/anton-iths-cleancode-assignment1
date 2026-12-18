using CrmApp.Models;
using CrmApp.Pricing.Pricings;

namespace CrmApp.Pricings;

public class Pricing
{
    private readonly Dictionary<string, IPricingRule> _rules;

    public Pricing(IEnumerable<IPricingRule> rules)
    {
        _rules = rules.ToDictionary(rule => rule.CustomerType);
    }

    public double Calc(Customer c, double price)
        => _rules.TryGetValue(c.Type, out var rule)
            ? rule.Calculate(price)
            : _rules["Standard"].Calculate(price);
}
