namespace GymRanker.BLL.Utils
{
    public static class WeightClassHelper
    {
        // IPF-style raw weight classes
        private static readonly decimal[] MaleLimits = { 59, 66, 74, 83, 93, 105, 120 };
        private static readonly decimal[] FemaleLimits = { 47, 52, 57, 63, 72, 84 };

        /// <summary>
        /// Buckets a bodyweight into the correct class string.
        /// If sex == "F" (case-insensitive), uses women's classes; otherwise uses men's.
        /// </summary>
        public static string Bucket(decimal bodyweightKg, string? sex = null)
        {
            var isFemale = string.Equals(sex, "F", StringComparison.OrdinalIgnoreCase);
            var limits = isFemale ? FemaleLimits : MaleLimits;

            foreach (var limit in limits)
            {
                if (bodyweightKg <= limit)
                    return $"{limit}kg";
            }

            // Above highest limit → the “+” class
            return isFemale
                ? $"{FemaleLimits.Last()}+kg"
                : $"{MaleLimits.Last()}+kg";
        }
    }
}
