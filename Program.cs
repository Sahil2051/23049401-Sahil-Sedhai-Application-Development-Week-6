using System;

public class Rectangle
{
    private double length;
    private double breadth;

    public double Length
    {
        get { return length; }
        set { length = value; }
    }

    public double Breadth
    {
        get { return breadth; }
        set { breadth = value; }
    }

    // Constructor for convenience
    public Rectangle(double length, double breadth)
    {
        this.length = length;
        this.breadth = breadth;
    }

    // Perimeter using 2(l + b)
    public double Perimeter()
    {
        return 2 * (Length + Breadth);
    }
}

class Program
{
    static void Main()
    {
        var rect = new Rectangle(5.0, 3.0);
        Console.WriteLine($"Length: {rect.Length}, Breadth: {rect.Breadth}, Perimeter: {rect.Perimeter()}");

        // Demonstrate CalculateFinalPrice with different strategies
        double originalPrice = 100.0;
        Console.WriteLine($"\nOriginal price: {originalPrice:C}");

        // Using predefined strategy methods (one by one)
        Console.WriteLine("No discount: " + Pricing.CalculateFinalPrice(originalPrice, Pricing.NoDiscount).ToString("C"));
        Console.WriteLine("10% discount: " + Pricing.CalculateFinalPrice(originalPrice, Pricing.TenPercent).ToString("C"));
        Console.WriteLine("20% discount: " + Pricing.CalculateFinalPrice(originalPrice, Pricing.TwentyPercent).ToString("C"));
        Console.WriteLine("$5 off (capped at price): " + Pricing.CalculateFinalPrice(originalPrice, Pricing.FiveDollarsOff).ToString("C"));

        // Using a lambda expression for 30% discount
        double finalWith30Percent = Pricing.CalculateFinalPrice(originalPrice, p => p * 0.30);
        Console.WriteLine("30% discount (lambda): " + finalWith30Percent.ToString("C"));

        // ---- invoke your demos ----
        Console.WriteLine();
        LinqTasks.RunDemo();            // squares, premium books, sorted students
        Console.WriteLine();
        NumbersProcessor.RunDemo();     // even numbers, numbers > 10
        Console.WriteLine();
        LinqAggregation.RunDemo();      // cashier aggregation, applicants checks, music queries
        Console.WriteLine();
        TourBookingReport.RunDemo();    // tour filters demo
        Console.WriteLine();
        TourBookingsTransform.RunDemo(); // transform + sort + display demo

        // Keep console open when running without debugger
        Console.WriteLine("\nPress Enter to exit...");
        Console.ReadLine();
    }
}