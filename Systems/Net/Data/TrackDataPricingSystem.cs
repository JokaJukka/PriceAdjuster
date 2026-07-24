using Game.Net;
using Game.Prefabs;

namespace PriceAdjuster.Systems.Net.Data
{
    public partial class TrackDataPricingSystem : AbstractNetDataPricingSystem<TrackData>
    {
        protected override float PriceCoefficient(TrackData detailData)
        {
            return detailData.m_TrackType switch
            {
                TrackTypes.Train => Mod.Settings.TrainTrackPriceMultiplier,
                TrackTypes.Tram => Mod.Settings.TramTrackPriceMultiplier,
                TrackTypes.Subway => Mod.Settings.SubwayTrackPriceMultiplier,
                _ => 1f
            };
        }

        protected override float UpkeepCoefficient(TrackData detailData)
        {
            return detailData.m_TrackType switch
            {
                TrackTypes.Train => Mod.Settings.TrainTrackUpkeepMultiplier,
                TrackTypes.Tram => Mod.Settings.TramTrackUpkeepMultiplier,
                TrackTypes.Subway => Mod.Settings.SubwayTrackUpkeepMultiplier,
                _ => 1f
            };
        }
    }
}