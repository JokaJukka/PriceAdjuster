using System.Collections.Generic;
using Colossal;
using PriceAdjuster.Settings;
using PriceAdjuster.Systems;

namespace PriceAdjuster.Locale
{
    public class LocaleEn : IDictionarySource
    {
        private readonly PriceSettings _settings;

        public LocaleEn(PriceSettings settings)
        {
            _settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                // Tabs & Groups
                { _settings.GetSettingsLocaleID(), "Price Adjuster" },
                { _settings.GetOptionTabLocaleID(PriceSettings.PricesTab), "Prices" },
                { _settings.GetOptionTabLocaleID(PriceSettings.UpkeepTab), "Upkeep" },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.UpkeepNotes)),
                    "Unlike the prices, upkeep seems to be quite balanced in the base game and is not generally recommended to change it."
                },
                { _settings.GetOptionTabLocaleID(PriceSettings.AdvancedTab), "Advanced" },
                { _settings.GetOptionGroupLocaleID(PriceSettings.PresetGroup), "Presets" },
                { _settings.GetOptionGroupLocaleID(PriceSettings.RoadTypeGroup), "Road multipliers" },
                { _settings.GetOptionGroupLocaleID(PriceSettings.TrackTypeGroup), "Track multipliers" },
                { _settings.GetOptionGroupLocaleID(PriceSettings.UtilityTypeGroup), "Utility multipliers" },
                { _settings.GetOptionGroupLocaleID(PriceSettings.MiscGroup), "Misc" },

                // Prices tab
                { _settings.GetOptionLabelLocaleID(nameof(PriceSettings.Preset)), "Preset" },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.Preset)),
                    "Configures the pricing with predefined preset"
                },
                {
                    _settings.GetEnumValueLocaleID(PriceSettings.PresetsEnum.CityPainter),
                    "City Painter (0.5x Base Game)"
                },
                {
                    _settings.GetEnumValueLocaleID(PriceSettings.PresetsEnum.Vanilla),
                    "Vanilla (Base Game prices)"
                },
                { _settings.GetEnumValueLocaleID(PriceSettings.PresetsEnum.Balanced), "Balanced (Recommended)" },
                { _settings.GetEnumValueLocaleID(PriceSettings.PresetsEnum.Realistic), "Realistic" },
                {
                    _settings.GetEnumValueLocaleID(PriceSettings.PresetsEnum.Hardcore),
                    "Hardcore"
                },
                { _settings.GetEnumValueLocaleID(PriceSettings.PresetsEnum.Custom), "Custom" },

                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.RoadPriceMultiplier)),
                    "Standard roads"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.RoadPriceMultiplier)),
                    "Sets the multiplier of a price of building roads. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.HighwayPriceMultiplier)),
                    "Highways"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.HighwayPriceMultiplier)),
                    "Sets the multiplier of a price of building highways. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.RoundaboutPriceMultiplier)),
                    "Roundabouts"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.RoundaboutPriceMultiplier)),
                    "Sets the multiplier of a price of building roundabouts and cul-de-sacs. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.TrainTrackPriceMultiplier)),
                    "Train tracks"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.TrainTrackPriceMultiplier)),
                    "Sets the multiplier of a price of building train tracks. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.TramTrackPriceMultiplier)),
                    "Tram tracks"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.TramTrackPriceMultiplier)),
                    "Sets the multiplier of a price of building tram tracks. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.SubwayTrackPriceMultiplier)),
                    "Subway tracks"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.SubwayTrackPriceMultiplier)),
                    "Sets the multiplier of a price of building subway tracks. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.LowVoltagePriceMultiplier)),
                    "Low voltage cables"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.LowVoltagePriceMultiplier)),
                    "Sets the multiplier of a price of building low voltage electric cables. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.HighVoltagePriceMultiplier)),
                    "High voltage cables"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.HighVoltagePriceMultiplier)),
                    "Sets the multiplier of a price of building high voltage electric cables. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.WaterPriceMultiplier)),
                    "Water pipes"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.WaterPriceMultiplier)),
                    "Sets the multiplier of a price of building water pipes. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.SewagePriceMultiplier)),
                    "Sewage pipes"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.SewagePriceMultiplier)),
                    "Sets the multiplier of a price of building sewage pipes. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.ResetCustomPricesButton)),
                    "Reset custom prices"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.ResetCustomPricesButton)),
                    "Resets the custom prices back to default vanilla settings."
                },
                {
                    _settings.GetOptionWarningLocaleID(nameof(PriceSettings.ResetCustomPricesButton)),
                    "Do you want to reset custom prices back to vanilla values? This cannot be undone."
                },

                // Upkeep tab
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.RoadUpkeepMultiplier)),
                    "Standard roads"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.RoadUpkeepMultiplier)),
                    "Sets the multiplier of a price of maintaining roads. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.HighwayUpkeepMultiplier)),
                    "Highways"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.HighwayUpkeepMultiplier)),
                    "Sets the multiplier of a price of maintaining highways. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.TrainTrackUpkeepMultiplier)),
                    "Train tracks"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.TrainTrackUpkeepMultiplier)),
                    "Sets the multiplier of a price of maintaining train tracks. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.TramTrackUpkeepMultiplier)),
                    "Tram tracks"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.TramTrackUpkeepMultiplier)),
                    "Sets the multiplier of a price of maintaining tram tracks. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.SubwayTrackUpkeepMultiplier)),
                    "Subway tracks"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.SubwayTrackUpkeepMultiplier)),
                    "Sets the multiplier of a price of maintaining subway tracks. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.LowVoltageUpkeepMultiplier)),
                    "Low voltage cables"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.LowVoltageUpkeepMultiplier)),
                    "Sets the multiplier of a price of maintaining low voltage electric cables. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.HighVoltageUpkeepMultiplier)),
                    "High voltage cables"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.HighVoltageUpkeepMultiplier)),
                    "Sets the multiplier of a price of maintaining high voltage electric cables. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.WaterUpkeepMultiplier)),
                    "Water pipes"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.WaterUpkeepMultiplier)),
                    "Sets the multiplier of a price of maintaining water pipes. 1 equals to vanilla game settings."
                },
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.SewageUpkeepMultiplier)),
                    "Sewage pipes"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.SewageUpkeepMultiplier)),
                    "Sets the multiplier of a price of maintaining sewage pipes. 1 equals to vanilla game settings."
                },

                // Advanced tab
                {
                    _settings.GetOptionLabelLocaleID(nameof(PriceSettings.ForceRecalculatePricesButton)),
                    "Force recalculate all prices"
                },
                {
                    _settings.GetOptionDescLocaleID(nameof(PriceSettings.ForceRecalculatePricesButton)),
                    "Forces the mod to recalculate all the modified prices; this shouldn't be necessary though."
                },
                {
                    _settings.GetOptionWarningLocaleID(nameof(PriceSettings.ForceRecalculatePricesButton)),
                    "Do you want to force recalculate all prices?"
                },

                // Welcome dialog
                { WelcomePopupSystem.PopupTitleKey, "Welcome to PriceAdjuster!" },
                {
                    WelcomePopupSystem.PopupMessageKey,
                    "This mod allows you to adjust prices of various construction prices. What preset do you want to use?\n You can always customize it in the game's settings."
                },
                { WelcomePopupSystem.PopupApplyBalancedKey, "Apply the \"Balanced\" preset" },
                { WelcomePopupSystem.PopupApplyRealisticKey, "Apply the \"Realistic\" preset" },
                { WelcomePopupSystem.PopupKeepVanillaKey, "Keep the base game settings for now" }
            };
        }

        public void Unload()
        {
        }
    }
}