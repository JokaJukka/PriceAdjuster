using Colossal.Json;
using Game.Settings;
using Game.UI;

namespace PriceAdjuster.Settings
{
    public sealed partial class PriceSettings
    {
        public enum PresetsEnum
        {
            CityPainter,
            Vanilla,
            Balanced,
            Realistic,
            Hardcore,
            Custom
        }

        [SettingsUIHidden] public float CustomRoadPriceMultiplier = 1f;
        [SettingsUIHidden] public float CustomHighwayPriceMultiplier = 1f;
        [SettingsUIHidden] public float CustomRoundaboutPriceMultiplier = 1f;
        [SettingsUIHidden] public float CustomTrainTrackPriceMultiplier = 1f;
        [SettingsUIHidden] public float CustomTramTrackPriceMultiplier = 1f;
        [SettingsUIHidden] public float CustomSubwayTrackPriceMultiplier = 1f;
        [SettingsUIHidden] public float CustomLowVoltagePriceMultiplier = 1f;
        [SettingsUIHidden] public float CustomHighVoltagePriceMultiplier = 1f;
        [SettingsUIHidden] public float CustomWaterPriceMultiplier = 1f;
        [SettingsUIHidden] public float CustomSewagePriceMultiplier = 1f;

        [SettingsUISection(PricesTab, PresetGroup)]
        public PresetsEnum Preset { get; set; }

        [Exclude]
        [SettingsUISlider(min = 0.5f, max = 40f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, RoadTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float RoadPriceMultiplier
        {
            get => Preset switch
            {
                PresetsEnum.CityPainter => 0.5f,
                PresetsEnum.Vanilla => 1f,
                PresetsEnum.Balanced => 2f,
                PresetsEnum.Realistic => 6f,
                PresetsEnum.Hardcore => 12f,
                PresetsEnum.Custom => CustomRoadPriceMultiplier
            };
            set => CustomRoadPriceMultiplier = value;
        }

        [Exclude]
        [SettingsUISlider(min = 0.5f, max = 40f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, RoadTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float HighwayPriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.CityPainter => 0.5f,
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 6.5f,
                    PresetsEnum.Realistic => 20f,
                    PresetsEnum.Hardcore => 40f,
                    PresetsEnum.Custom => CustomHighwayPriceMultiplier
                };
            }
            set => CustomHighwayPriceMultiplier = value;
        }

        [Exclude]
        [SettingsUISlider(min = 0.5f, max = 40f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, RoadTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float RoundaboutPriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.CityPainter => 0.5f,
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 2f,
                    PresetsEnum.Realistic => 5f,
                    PresetsEnum.Hardcore => 10f,
                    PresetsEnum.Custom => CustomRoundaboutPriceMultiplier
                };
            }
            set => CustomRoundaboutPriceMultiplier = value;
        }

        [Exclude]
        [SettingsUISlider(min = 0.5f, max = 40f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, TrackTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float TrainTrackPriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.CityPainter => 0.5f,
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 4f,
                    PresetsEnum.Realistic => 12f,
                    PresetsEnum.Hardcore => 24f,
                    PresetsEnum.Custom => CustomTrainTrackPriceMultiplier
                };
            }
            set => CustomTrainTrackPriceMultiplier = value;
        }

        [Exclude]
        [SettingsUISlider(min = 0.5f, max = 40f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, TrackTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float TramTrackPriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.CityPainter => 0.5f,
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 6.5f,
                    PresetsEnum.Realistic => 20f,
                    PresetsEnum.Hardcore => 40f,
                    PresetsEnum.Custom => CustomTramTrackPriceMultiplier
                };
            }
            set => CustomTramTrackPriceMultiplier = value;
        }

        [Exclude]
        [SettingsUISlider(min = 0.5f, max = 40f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, TrackTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float SubwayTrackPriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.CityPainter => 0.5f,
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 6.5f,
                    PresetsEnum.Realistic => 20f,
                    PresetsEnum.Hardcore => 40f,
                    PresetsEnum.Custom => CustomSubwayTrackPriceMultiplier
                };
            }
            set => CustomSubwayTrackPriceMultiplier = value;
        }

        [Exclude]
        [SettingsUISlider(min = 0.5f, max = 40f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, UtilityTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float LowVoltagePriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.CityPainter => 0.5f,
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 3.5f,
                    PresetsEnum.Realistic => 10f,
                    PresetsEnum.Hardcore => 20f,
                    PresetsEnum.Custom => CustomLowVoltagePriceMultiplier
                };
            }
            set => CustomLowVoltagePriceMultiplier = value;
        }

        [Exclude]
        [SettingsUISlider(min = 0.5f, max = 40f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, UtilityTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float HighVoltagePriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.CityPainter => 0.5f,
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 5f,
                    PresetsEnum.Realistic => 15f,
                    PresetsEnum.Hardcore => 30f,
                    PresetsEnum.Custom => CustomHighVoltagePriceMultiplier
                };
            }
            set => CustomHighVoltagePriceMultiplier = value;
        }

        [Exclude]
        [SettingsUISlider(min = 0.5f, max = 40f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, UtilityTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float WaterPriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.CityPainter => 0.5f,
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 3f,
                    PresetsEnum.Realistic => 8f,
                    PresetsEnum.Hardcore => 16f,
                    PresetsEnum.Custom => CustomWaterPriceMultiplier
                };
            }
            set => CustomWaterPriceMultiplier = value;
        }

        [Exclude]
        [SettingsUISlider(min = 0.5f, max = 40f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, UtilityTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float SewagePriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.CityPainter => 0.5f,
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 3f,
                    PresetsEnum.Realistic => 8f,
                    PresetsEnum.Hardcore => 16f,
                    PresetsEnum.Custom => CustomSewagePriceMultiplier
                };
            }
            set => CustomSewagePriceMultiplier = value;
        }

        [Exclude]
        [SettingsUISection(PricesTab, MiscGroup)]
        [SettingsUIButton]
        [SettingsUIConfirmation]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public bool ResetCustomPricesButton
        {
            get => false;
            set
            {
                if (value) ResetCustomPrices();
            }
        }

        private bool IsNotCustomPreset()
        {
            return Preset != PresetsEnum.Custom;
        }

        private void ResetPrices()
        {
            Preset = PresetsEnum.Vanilla;
        }

        private void ResetCustomPrices()
        {
            CustomRoadPriceMultiplier = 1f;
            CustomHighwayPriceMultiplier = 1f;
            CustomRoundaboutPriceMultiplier = 1f;
            CustomTrainTrackPriceMultiplier = 1f;
            CustomTramTrackPriceMultiplier = 1f;
            CustomSubwayTrackPriceMultiplier = 1f;
            CustomLowVoltagePriceMultiplier = 1f;
            CustomHighVoltagePriceMultiplier = 1f;
            CustomWaterPriceMultiplier = 1f;
            CustomSewagePriceMultiplier = 1f;
        }
    }
}