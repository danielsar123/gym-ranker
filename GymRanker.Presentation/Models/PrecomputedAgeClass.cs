using System.Xml.Linq;

namespace GymRanker.Presentation.Models
{
    public class PrecomputedAgeClass
    {
        public Dictionary<string, GlobalMetrics> Global { get; set; }
        public Dictionary<string, SexNode> Sex { get; set; }
    }
}
