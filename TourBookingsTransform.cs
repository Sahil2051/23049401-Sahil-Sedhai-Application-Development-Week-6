using System;
using System.Collections.Generic;
using System.Linq;

public record TourSummary(string CustomerName, string Destination, string Category, decimal Price);

public static class TourBookingsTransform
{
    /// <summary>
    /// Transforms bookings into a summary (CustomerName, Destination, Category)
    /// and sorts so Domestic appear first, then International; within each category sorted by Price ascending.
    /// </summary>
    public static IEnumerable<TourSummary> TransformAndSort(IEnumerable<TourBooking> bookings)
    {
        if (bookings is null) throw new ArgumentNullException(nameof(bookings));

        // Order by category rank (Domestic = 0, International = 1) then by price
        return bookings
            .OrderBy(b => b.IsInternational ? 1 : 0)
            .ThenBy(b => b.Price)
            .Select(b => new TourSummary(
                CustomerName: b.CustomerName,
                Destination: b.Destination,
                Category: b.IsInternational ? "International" : "Domestic",
                Price: b.Price
            ));
    }

    /// <summary>
    /// Helper to print the transformed list in a clean format.
    /// Call TourBookingsTransform.RunDemo() from Program.Main() or call TransformAndSort(...) directly.
    /// </summary>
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

        var report = TransformAndSort(bookings);

        Console.WriteLine("CustomerName\t|\tDestination\t|\tCategory\t|\tPrice");
        Console.WriteLine(new string('-', 80));
        foreach (var item in report)
        {
            Console.WriteLine($"{item.CustomerName}\t|\t{item.Destination}\t|\t{item.Category}\t|\tRs. {item.Price:N2}");
        }
    }
}