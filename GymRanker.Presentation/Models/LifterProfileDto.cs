namespace GymRanker.Presentation.Models
{
    public class LifterProfileDto
    {
        public string? Sex { get; set; }          // "M" | "F"
        public decimal? Age { get; set; }         // used to compute AgeClass
        public string Unit { get; set; } = "kg";  // still useful for UI labels

        // Choice: "Global" or "Specific"
        public string Mode { get; set; } = "Global";

        // Global path
        public string GlobalMetric { get; set; } = "Wilks"; // "Wilks" | "Dots"
        public decimal? GlobalValue { get; set; }           // user-entered Wilks/Dots

        // Specific path
        public decimal? BodyweightKg { get; set; }          // to pick weight class
        public string Tested { get; set; } = "Any";         // "Tested" | "Untested" | "Any"
        public string Equipment { get; set; } = "Any";      // "all" | "raw" | "single-ply" | "multi-ply" | "Any"
        public string Lift { get; set; } = "Bench";         // "Bench" | "Squat" | "Deadlift"
        public decimal? LiftValueKg { get; set; }           // actual bench/squat/dead value

        // convenience
        public decimal? SquatKg { get; set; }
        public decimal? BenchKg { get; set; }
        public decimal? DeadliftKg { get; set; } // optional if you prefer individual boxes
    }
}