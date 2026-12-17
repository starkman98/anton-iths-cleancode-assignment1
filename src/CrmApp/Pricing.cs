using CrmApp.Models;

namespace CrmApp;

public static class Pricing
{
    private static readonly double _vatMultiplier = 1.25;
    private static readonly double _premiumDiscount = 0.1;
    private static readonly double _vipDiscount = 0.2;
    public static double Calc(Customer c, double price) => c.Type switch
    {
        "Premium" => CalculatePremiumPrice(price),
        "VIP" => CalculateVipPrice(price),
        _ => CalculateStandardPrice(price)
    };

    private static double CalculateStandardPrice(double price)
        => price * _vatMultiplier;

    private static double CalculatePremiumPrice(double price)
        => (price - price * _premiumDiscount) * _vatMultiplier;

    private static double CalculateVipPrice(double price)
        => price * _vatMultiplier - price * _vipDiscount;
}
