using System;

public delegate double DiscountStrategy(double originalPrice);

public static class Pricing
{
    /// <summary>
    /// Calculates the final payable amount by applying a discount strategy.
    /// The delegate should return the discount amount (not the final price).
    /// </summary>
    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
    {
        if (originalPrice < 0) throw new ArgumentOutOfRangeException(nameof(originalPrice), "Original price cannot be negative.");
        if (strategy is null) throw new ArgumentNullException(nameof(strategy));

        double discount = strategy(originalPrice);
        if (discount < 0) discount = 0;

        double final = originalPrice - discount;
        return final < 0 ? 0 : final;
    }

    // Example strategy methods (return discount amount)
    public static double NoDiscount(double originalPrice) => 0.0;
    public static double TenPercent(double originalPrice) => originalPrice * 0.10;
    public static double TwentyPercent(double originalPrice) => originalPrice * 0.20;
    public static double FiveDollarsOff(double originalPrice) => Math.Min(5.0, originalPrice);
}