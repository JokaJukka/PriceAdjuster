using Game.Settings;

namespace PriceAdjuster.Settings
{
    public sealed partial class PriceSettings
    {
        [Colossal.Json.Exclude]
        [SettingsUISection(AdvancedTab, MiscGroup)]
        [SettingsUIButton]
        [SettingsUIConfirmation]
        public bool ForceRecalculatePricesButton
        {
            get => false;
            set
            {
                if (value) Mod.SchedulePriceRecalculation();
            }
        }
    }
}