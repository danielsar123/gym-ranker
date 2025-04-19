
namespace GymRanker.BLL.Utils
{
    public static class WeightClassHelper
    {
        public static string Bucket(decimal bodyweightKg)
        {
            if (bodyweightKg <= 59.0M) return "59kg";
            if (bodyweightKg <= 66.0M) return "66kg";
            if (bodyweightKg <= 74.0M) return "74kg";
            if (bodyweightKg <= 83.0M) return "83kg";
            if (bodyweightKg <= 93.0M) return "93kg";
            if (bodyweightKg <= 105.0M) return "105kg";
            if (bodyweightKg <= 120.0M) return "120kg";
            return "120+kg";
        }
    }
}
