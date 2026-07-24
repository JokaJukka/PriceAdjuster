using Game.Net;
using Game.Prefabs;

namespace PriceAdjuster.Systems.Net.Composition
{
    public partial class TrackCompositionPricingSystem : AbstractNetCompositionPricingSystem<TrackComposition>
    {
        protected override float PriceCoefficient(TrackComposition detailData)
        {
            return detailData.m_TrackType switch
            {
                TrackTypes.Train => Mod.Settings.TrainTrackPriceMultiplier,
                TrackTypes.Tram => Mod.Settings.TramTrackPriceMultiplier,
                TrackTypes.Subway => Mod.Settings.SubwayTrackPriceMultiplier,
                _ => 1f
            };
        }

        protected override float UpkeepCoefficient(TrackComposition detailData)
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