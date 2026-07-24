using Game.Prefabs;

namespace PriceAdjuster.Systems.Net.UI
{
    public partial class UIRoadPricingSystem : AbstractUINetPricingSystem<RoadData>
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