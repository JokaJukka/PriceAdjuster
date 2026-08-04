using Game.Settings;
using Game.UI;

namespace PriceAdjuster.Settings
{
    public sealed partial class PriceSettings
    {
        public enum PresetsEnum
        {
            Vanilla,
            Balanced,
            Realistic,
            Custom
        }

        [SettingsUIHidden] protected float CustomRoadPriceMultiplier = 1f;
        [SettingsUIHidden] protected float CustomHighwayPriceMultiplier = 1f;
        [SettingsUIHidden] protected float CustomRoundaboutPriceMultiplier = 1f;
        [SettingsUIHidden] protected float CustomTrainTrackPriceMultiplier = 1f;
        [SettingsUIHidden] protected float CustomTramTrackPriceMultiplier = 1f;
        [SettingsUIHidden] protected float CustomSubwayTrackPriceMultiplier = 1f;
        [SettingsUIHidden] protected float CustomLowVoltagePriceMultiplier = 1f;
        [SettingsUIHidden] protected float CustomHighVoltagePriceMultiplier = 1f;
        [SettingsUIHidden] protected float CustomWaterPriceMultiplier = 1f;
        [SettingsUIHidden] protected float CustomSewagePriceMultiplier = 1f;

        [SettingsUISection(PricesTab, PresetGroup)]
        public PresetsEnum Preset { get; set; }

        [Colossal.Json.Exclude]
        [SettingsUISlider(min = 0.5f, max = 25f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, RoadTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float RoadPriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 2f,
                    PresetsEnum.Realistic => 6f,
                    _ => CustomRoadPriceMultiplier
                };
            }
            set => CustomRoadPriceMultiplier = value;
        }

        [Colossal.Json.Exclude]
        [SettingsUISlider(min = 0.5f, max = 25f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, RoadTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float HighwayPriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 6.5f,
                    PresetsEnum.Realistic => 20f,
                    _ => CustomHighwayPriceMultiplier
                };
            }
            set => CustomHighwayPriceMultiplier = value;
        }

        [Colossal.Json.Exclude]
        [SettingsUISlider(min = 0.5f, max = 25f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, RoadTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float RoundaboutPriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 2f,
                    PresetsEnum.Realistic => 5f,
                    _ => CustomRoundaboutPriceMultiplier
                };
            }
            set => CustomRoundaboutPriceMultiplier = value;
        }

        [Colossal.Json.Exclude]
        [SettingsUISlider(min = 0.5f, max = 25f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, TrackTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float TrainTrackPriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 4f,
                    PresetsEnum.Realistic => 12f,
                    _ => CustomTrainTrackPriceMultiplier
                };
            }
            set => CustomTrainTrackPriceMultiplier = value;
        }

        [Colossal.Json.Exclude]
        [SettingsUISlider(min = 0.5f, max = 25f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, TrackTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float TramTrackPriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 6.5f,
                    PresetsEnum.Realistic => 20f,
                    _ => CustomTramTrackPriceMultiplier
                };
            }
            set => CustomTramTrackPriceMultiplier = value;
        }

        [Colossal.Json.Exclude]
        [SettingsUISlider(min = 0.5f, max = 25f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, TrackTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float SubwayTrackPriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 6.5f,
                    PresetsEnum.Realistic => 20f,
                    _ => CustomSubwayTrackPriceMultiplier
                };
            }
            set => CustomSubwayTrackPriceMultiplier = value;
        }

        [Colossal.Json.Exclude]
        [SettingsUISlider(min = 0.5f, max = 25f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, UtilityTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float LowVoltagePriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 3.5f,
                    PresetsEnum.Realistic => 10f,
                    _ => CustomLowVoltagePriceMultiplier
                };
            }
            set => CustomLowVoltagePriceMultiplier = value;
        }

        [Colossal.Json.Exclude]
        [SettingsUISlider(min = 0.5f, max = 25f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, UtilityTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float HighVoltagePriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 5f,
                    PresetsEnum.Realistic => 15f,
                    _ => CustomHighVoltagePriceMultiplier
                };
            }
            set => CustomHighVoltagePriceMultiplier = value;
        }

        [Colossal.Json.Exclude]
        [SettingsUISlider(min = 0.5f, max = 25f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, UtilityTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float WaterPriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 3f,
                    PresetsEnum.Realistic => 8f,
                    _ => CustomWaterPriceMultiplier
                };
            }
            set => CustomWaterPriceMultiplier = value;
        }

        [Colossal.Json.Exclude]
        [SettingsUISlider(min = 0.5f, max = 25f, step = 0.5f, unit = Unit.kFloatTwoFractions)]
        [SettingsUISection(PricesTab, UtilityTypeGroup)]
        [SettingsUIDisableByCondition(typeof(PriceSettings), nameof(IsNotCustomPreset))]
        public float SewagePriceMultiplier
        {
            get
            {
                return Preset switch
                {
                    PresetsEnum.Vanilla => 1f,
                    PresetsEnum.Balanced => 3f,
                    PresetsEnum.Realistic => 8f,
                    _ => CustomSewagePriceMultiplier
                };
            }
            set => CustomSewagePriceMultiplier = value;
        }

        [Colossal.Json.Exclude]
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