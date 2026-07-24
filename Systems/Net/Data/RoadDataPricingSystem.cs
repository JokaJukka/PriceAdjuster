using Game.Prefabs;

namespace PriceAdjuster.Systems.Net.Data
{
    public partial class RoadDataPricingSystem : AbstractNetDataPricingSystem<RoadData>
    {
        protected override float PriceCoefficient(RoadData detailData)
        {
            return (detailData.m_Flags & RoadFlags.UseHighwayRules) != 0
                ? Mod.Settings.HighwayPriceMultiplier
                : Mod.Settings.RoadPriceMultiplier;
        }

        protected override float UpkeepCoefficient(RoadData detailData)
        {
            return (detailData.m_Flags & RoadFlags.UseHighwayRules) != 0
                ? Mod.Settings.HighwayUpkeepMultiplier
                : Mod.Settings.RoadUpkeepMultiplier;
        }
    }
}