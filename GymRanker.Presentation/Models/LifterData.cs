namespace GymRanker.Presentation.Models
{
    public class LifterData
    {
        public double Best3BenchKg { get; }
        public double Best3SquatKg { get; }
        public double Best3DeadliftKg { get; }
        public double Dots { get; }
        public double Wilks { get; }
        public string Equipment { get; }

        public double BenchPct { get; set; }
        public double SquatPct { get; set; }
        public double DeadliftPct { get; set; }
        public double DotsPct { get; set; }
        public double WilksPct { get; set; }
    }
}
