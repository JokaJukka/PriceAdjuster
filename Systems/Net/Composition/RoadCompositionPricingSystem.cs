using Game.Prefabs;

namespace PriceAdjuster.Systems.Net.Composition
{
    public partial class RoadCompositionPricingSystem : AbstractNetCompositionPricingSystem<RoadComposition>
    {
        protected override float PriceCoefficient(RoadComposition detailData)
        {
            return (detailData.m_Flags & RoadFlags.UseHighwayRules) != 0
                ? Mod.Settings.HighwayPriceMultiplier
                : Mod.Settings.RoadPriceMultiplier;
        }

        protected override float UpkeepCoefficient(RoadComposition detailData)
        {
            return (detailData.m_Flags & RoadFlags.UseHighwayRules) != 0
                ? Mod.Settings.HighwayUpkeepMultiplier
                : Mod.Settings.RoadUpkeepMultiplier;
        }
    }
}