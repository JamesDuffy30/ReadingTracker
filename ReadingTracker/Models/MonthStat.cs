namespace ReadingTracker.Models;

// One row of the "books per month" chart
public class MonthStat
{
    public string Month { get; set; } = "";
    public int Count { get; set; }
    public double Fraction { get; set; } // 0 to 1, for the bar's length
}