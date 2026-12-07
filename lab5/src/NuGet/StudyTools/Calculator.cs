namespace StudyTools;
public class Calculator
{
    public decimal Rent(decimal dailyRate, int days) {
        if (dailyRate < 0 || days < 1) throw new System.ArgumentException("Invalid rental period or rate");
        return Helper.Total(dailyRate, days);
    }
    internal decimal MonthlyEstimate(decimal dailyRate) => Helper.Total(dailyRate, 30);
}
internal static class Helper
{
    internal static decimal Total(decimal dailyRate, int days) => dailyRate * days;
}
