using Game.Prefabs;

namespace PriceAdjuster.Systems.Net.Data
{
    public partial class
        ElectricityConnectionDataPricingSystem : AbstractNetDataPricingSystem<ElectricityConnectionData>
    {
        protected override float PriceCoefficient(ElectricityConnectionData detailData)
        {
            return detailData.m_Voltage switch
            {
                ElectricityConnection.Voltage.Low => Mod.Settings.LowVoltagePriceMultiplier,
                ElectricityConnection.Voltage.High => Mod.Settings.HighVoltagePriceMultiplier,
                _ => 1f
            };
        }

        protected override float UpkeepCoefficient(ElectricityConnectionData detailData)
        {
            return detailData.m_Voltage switch
            {
                ElectricityConnection.Voltage.Low => Mod.Settings.LowVoltageUpkeepMultiplier,
                ElectricityConnection.Voltage.High => Mod.Settings.HighVoltageUpkeepMultiplier,
                _ => 1f
            };
        }
    }
}