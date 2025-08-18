// Keep the same namespace your code already uses.
namespace GymRanker.BLL.Utils
{
    public static class AgeClassHelper
    {
        /// <summary>
        /// Maps a numeric age to your precomputed JSON bands:
        /// 5-12, 13-15, 16-17, 18-19, 20-23, 23-34, 35-39, 40-44, 45-49,
        /// 50-54, 55-59, 60-64, 65-69, 70-74, 75-79, 80-999
        /// </summary>
        public static string ToAgeClass(decimal age)
        {
            // Clamp below/above to the edge buckets
            if (age < 5) return "5-12";
            if (age <= 12) return "5-12";
            if (age <= 15) return "13-15";
            if (age <= 17) return "16-17";
            if (age <= 19) return "18-19";
            if (age <= 23) return "20-23";
            if (age <= 34) return "23-34";
            if (age <= 39) return "35-39";
            if (age <= 44) return "40-44";
            if (age <= 49) return "45-49";
            if (age <= 54) return "50-54";
            if (age <= 59) return "55-59";
            if (age <= 64) return "60-64";
            if (age <= 69) return "65-69";
            if (age <= 74) return "70-74";
            if (age <= 79) return "75-79";
            return "80-999";
        }
    }
}
