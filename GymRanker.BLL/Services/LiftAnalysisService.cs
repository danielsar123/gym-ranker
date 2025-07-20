using GymRanker.BLL.Services;

public class LiftAnalysisService
{
    private readonly PrecomputedStats _stats;

    public LiftAnalysisService(PrecomputedStats stats)
    {
        _stats = stats;
    }

    public Task<double> GetUserPercentileAsync(
        decimal userTotalKg, string sex = null, string weightClass = null)
    {
        string s = string.IsNullOrEmpty(sex) ? "All" : sex;
        double ut = (double)userTotalKg;
        return Task.FromResult(
            _stats.GetPercentile(s, weightClass, ut)
        );
    }

    public Task<Dictionary<string, double>> GetAverageTotalByClassAsync(string sex = null)
    {
        // choose the correct bucket list
        var classes = sex == "F"
            ? new[] { "47kg", "52kg", "57kg", "63kg", "72kg", "84kg", "84+kg" }
            : new[] { "59kg", "66kg", "74kg", "83kg", "93kg", "105kg", "120kg", "120+kg" };

        // build the result from the precomputed averages
        var dict = classes.ToDictionary(
            wc => wc,
            wc => _stats.GetAverage(string.IsNullOrEmpty(sex) ? "All" : sex, wc)
        );

        return Task.FromResult(dict);
    }
}
