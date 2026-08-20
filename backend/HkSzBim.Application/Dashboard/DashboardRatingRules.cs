using HkSzBim.Application.DTOs;

namespace HkSzBim.Application.Dashboard;

public static class DashboardRatingRules
{
    public static decimal CompletionRate(int total, int done)
    {
        if (total <= 0) return 100m;
        return Math.Round((decimal)done / total * 100m, 2);
    }

    public static DashboardRating Rate(int total, int done, int overdue)
    {
        var rate = total <= 0 ? 1m : (decimal)done / total;

        if (overdue > 2 || rate < 0.5m) return DashboardRating.Red;
        if ((overdue > 0 && overdue <= 2) || (rate >= 0.5m && rate < 0.8m)) return DashboardRating.Yellow;
        return DashboardRating.Green;
    }
}