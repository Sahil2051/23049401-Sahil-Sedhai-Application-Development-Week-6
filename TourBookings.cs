using System;
using System.Collections.Generic;
using System.Linq;

public record TourBooking(string CustomerName, string Destination, decimal Price, int DurationInDay, bool IsInternational);

public static class TourBookingReport
{
    public static IEnumerable<TourBooking> GetToursAbovePrice(IEnumerable<TourBooking> bookings, decimal threshold = 10000m)
    {
        if (bookings is null) throw new ArgumentNullException(nameof(bookings));
        return bookings.Where(b => b.Price > threshold);
    }

    public static IEnumerable<TourBooking> GetToursLongerThan(IEnumerable<TourBooking> bookings, int days = 4)
    {
        if (bookings is null) throw new ArgumentNullException(nameof(bookings));
        return bookings.Where(b => b.DurationInDay > days);
    }

    // Demo runner — call TourBookingReport.RunDemo() from Program.Main()
    public static void RunDemo()
    {
        var bookings = new List<TourBooking>
        {
            new("Aisha Khan", "Maldives", 25000m, 7, true),
            new("Ravi Kumar", "Manali", 8500m, 5, false),
            new("Sara Lee", "Thailand", 12000m, 6, true),
            new("Bimal Rai", "Pokhara", 6000m, 3, false),
            new("Maya Singh", "Dubai", 18000m, 4, true),
            new("Omar Ali", "Goa", 11000m, 5, false)
        };

        Console.WriteLine("Tours priced above Rs. 10,000:");
        foreach (var t in GetToursAbovePrice(bookings, 10000m))
            Console.WriteLine($"{t.CustomerName} -> {t.Destination} | Rs. {t.Price:N2} | {t.DurationInDay} days | International: {t.IsInternational}");

        Console.WriteLine("\nTours with duration more than 4 days:");
        foreach (var t in GetToursLongerThan(bookings, 4))
            Console.WriteLine($"{t.CustomerName} -> {t.Destination} | Rs. {t.Price:N2} | {t.DurationInDay} days | International: {t.IsInternational}");
    }
}