using System;
using System.Collections.Generic;
using System.Linq;

public record CashierSales(string CashierName, decimal Sales);
public record Applicant(string Name, int Age);
public record Music(string Title, int DurationSeconds);

public static class LinqAggregation
{
    public static void RunDemo()
    {
        RunCashierSalesDemo();
        Console.WriteLine();
        RunApplicantsDemo();
        Console.WriteLine();
        RunMusicDemo();
    }

    // Aggregation Operator demo
    private static void RunCashierSalesDemo()
    {
        var daily = new List<CashierSales>
        {
            new("Aisha", 1250.50m),
            new("Bimal", 980.00m),
            new("Carmen", 1500.75m),
            new("Dilan", 430.25m),
            new("Esha", 2100.00m)
        };

        int totalCashiers = daily.Count;
        decimal totalSales = daily.Sum(c => c.Sales);
        decimal highest = daily.Max(c => c.Sales);
        decimal lowest = daily.Min(c => c.Sales);
        double average = (double)daily.Average(c => c.Sales);

        Console.WriteLine("Cashier sales aggregation:");
        Console.WriteLine($"Total cashiers: {totalCashiers}");
        Console.WriteLine($"Total sales: Rs. {totalSales:N2}");
        Console.WriteLine($"Highest sale: Rs. {highest:N2}");
        Console.WriteLine($"Lowest sale: Rs. {lowest:N2}");
        Console.WriteLine($"Average sale: Rs. {average:N2}");
    }

    // Quantifier Operators demo (Any / All)
    private static void RunApplicantsDemo()
    {
        var applicants = new List<Applicant>
        {
            new("Ravi", 17),
            new("Sana", 19),
            new("Tahir", 16),
            new("Maya", 20)
        };

        bool anyUnder18 = applicants.Any(a => a.Age < 18);
        bool allAbove16 = applicants.All(a => a.Age > 16);

        Console.WriteLine("Applicants checks:");
        Console.WriteLine($"Any applicant under 18: {anyUnder18}");
        Console.WriteLine($"All applicants above 16: {allAbove16}");
    }

    // Element Operators demo (First, Last, FirstOrDefault)
    private static void RunMusicDemo()
    {
        var playlist = new List<Music>
        {
            new("Intro", 180),        // 3:00
            new("Ballad", 260),       // 4:20
            new("Uplift", 320),       // 5:20
            new("Epic Finale", 720),  // 12:00
            new("Outro", 200)         // 3:20
        };

        // First and Last
        var firstSong = playlist.First();
        var lastSong = playlist.Last();

        // First song with duration above 4 minutes (240 seconds)
        var firstAbove4Min = playlist.First(s => s.DurationSeconds > 240);

        // Safe result for first song longer than 10 minutes (600 seconds)
        var firstAbove10MinOrDefault = playlist.FirstOrDefault(s => s.DurationSeconds > 600);

        Console.WriteLine("Music element operations:");
        Console.WriteLine($"First song: {firstSong.Title} ({FormatDuration(firstSong.DurationSeconds)})");
        Console.WriteLine($"Last song: {lastSong.Title} ({FormatDuration(lastSong.DurationSeconds)})");
        Console.WriteLine($"First song > 4 minutes: {firstAbove4Min.Title} ({FormatDuration(firstAbove4Min.DurationSeconds)})");

        if (firstAbove10MinOrDefault is not null)
            Console.WriteLine($"First song > 10 minutes: {firstAbove10MinOrDefault.Title} ({FormatDuration(firstAbove10MinOrDefault.DurationSeconds)})");
        else
            Console.WriteLine("No song longer than 10 minutes found (FirstOrDefault returned null).");
    }

    private static string FormatDuration(int seconds)
    {
        return TimeSpan.FromSeconds(seconds).ToString(@"m\:ss");
    }
}