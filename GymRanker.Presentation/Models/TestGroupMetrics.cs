namespace GymRanker.Presentation.Models
{
    public class TestGroupMetrics
    {
        public Dictionary<string, EquipmentMetrics> Equipment { get; set; }
            = new Dictionary<string, EquipmentMetrics>(StringComparer.OrdinalIgnoreCase);
    }
}
