using Game.Settings;
using Game.UI;

namespace PriceAdjuster.Settings
{
    public sealed partial class PriceSettings
    {
        [SettingsUIMultilineText]
        [SettingsUISection(UpkeepTab, TopGroup)]
        public string UpkeepNotes => string.Empty;

        [SettingsUISlider(min = 0.1f, max = 4f, step = 0.1f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(UpkeepTab, RoadTypeGroup)]
        public float RoadUpkeepMultiplier { get; set; } = 1f;

        [SettingsUISlider(min = 0.1f, max = 4f, step = 0.1f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(UpkeepTab, RoadTypeGroup)]
        public float HighwayUpkeepMultiplier { get; set; } = 1f;

        [SettingsUISlider(min = 0.1f, max = 4f, step = 0.1f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(UpkeepTab, TrackTypeGroup)]
        public float TrainTrackUpkeepMultiplier { get; set; } = 1f;

        [SettingsUISlider(min = 0.1f, max = 4f, step = 0.1f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(UpkeepTab, TrackTypeGroup)]
        public float TramTrackUpkeepMultiplier { get; set; } = 1f;

        [SettingsUISlider(min = 0.1f, max = 4f, step = 0.1f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(UpkeepTab, TrackTypeGroup)]
        public float SubwayTrackUpkeepMultiplier { get; set; } = 1f;

        [SettingsUISlider(min = 0.1f, max = 4f, step = 0.1f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(UpkeepTab, UtilityTypeGroup)]
        public float LowVoltageUpkeepMultiplier { get; set; } = 1f;

        [SettingsUISlider(min = 0.1f, max = 4f, step = 0.1f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(UpkeepTab, UtilityTypeGroup)]
        public float HighVoltageUpkeepMultiplier { get; set; } = 1f;

        [SettingsUISlider(min = 0.1f, max = 4f, step = 0.1f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(UpkeepTab, UtilityTypeGroup)]
        public float WaterUpkeepMultiplier { get; set; } = 1f;

        [SettingsUISlider(min = 0.1f, max = 4f, step = 0.1f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(UpkeepTab, UtilityTypeGroup)]
        public float SewageUpkeepMultiplier { get; set; } = 1f;

        private void ResetUpkeep()
        {
            RoadUpkeepMultiplier = 1f;
            HighwayUpkeepMultiplier = 1f;
            TrainTrackUpkeepMultiplier = 1f;
            TramTrackUpkeepMultiplier = 1f;
            SubwayTrackUpkeepMultiplier = 1f;
            LowVoltageUpkeepMultiplier = 1f;
            HighVoltageUpkeepMultiplier = 1f;
            WaterUpkeepMultiplier = 1f;
            SewageUpkeepMultiplier = 1f;
        }
    }
}