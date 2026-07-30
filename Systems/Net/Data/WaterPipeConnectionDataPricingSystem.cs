using Game.Prefabs;

namespace PriceAdjuster.Systems.Net.Data
{
    public partial class
        WaterPipeConnectionDataPricingSystem : AbstractNetDataPricingSystem<WaterPipeConnectionData>
    {
        protected override float PriceCoefficient(WaterPipeConnectionData detailData)
        {
            // combined pipe has stored price for water & sewage together, not for individual pipes
            if (detailData.m_FreshCapacity > 0 && detailData.m_SewageCapacity > 0)
            {
                return (Mod.Settings.WaterPriceMultiplier + Mod.Settings.SewagePriceMultiplier) / 2;
            }
            if (detailData.m_FreshCapacity > 0)
                return Mod.Settings.WaterPriceMultiplier;
            
            if (detailData.m_SewageCapacity > 0)
                return Mod.Settings.SewagePriceMultiplier;
            
            return 1f;
        }

        protected override float UpkeepCoefficient(WaterPipeConnectionData detailData)
        {
            // combined pipe has stored upkeep for water & sewage together, not for individual pipes
            if (detailData.m_FreshCapacity > 0 && detailData.m_SewageCapacity > 0)
            {
                return (Mod.Settings.WaterUpkeepMultiplier + Mod.Settings.SewageUpkeepMultiplier) / 2;
            }
            if (detailData.m_FreshCapacity > 0)
                return Mod.Settings.WaterUpkeepMultiplier;

            if (detailData.m_SewageCapacity > 0)
                return Mod.Settings.SewageUpkeepMultiplier;
            
            return 1f;
        }
    }
}