using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;
using PriceAdjuster.Locale;
using PriceAdjuster.Settings;
using PriceAdjuster.Systems;
using PriceAdjuster.Systems.Net.Composition;
using PriceAdjuster.Systems.Net.Data;
using PriceAdjuster.Systems.Net.Lookup;
using PriceAdjuster.Systems.Prefab;
using UnityEngine;
using UISubnetPricingSystem = PriceAdjuster.Systems.Subnet.UISubnetPricingSystem;

namespace PriceAdjuster
{
    public class Mod : IMod
    {
        public static readonly ILog LOG = LogManager.GetLogger($"{nameof(PriceAdjuster)}.{nameof(Mod)}")
            .SetShowsErrorsInUI(false);

        public static float ScheduledRecalculationTime { get; private set; } = -1f;

        public static PriceSettings Settings { get; private set; }

        public void OnLoad(UpdateSystem updateSystem)
        {
            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
                LOG.InfoFormat("Current mod asset at {0}", asset.path);

            Settings = new PriceSettings(this);
            Settings.RegisterInOptionsUI();
            GameManager.instance.localizationManager.AddSource("en-US", new LocaleEn(Settings));

            AssetDatabase.global.LoadSettings(nameof(PriceAdjuster), Settings);

            // Welcome popup
            updateSystem.UpdateAt<WelcomePopupSystem>(SystemUpdatePhase.Modification1);

            // Prefab updates
            updateSystem.UpdateAt<NetObjectPricingSystem>(SystemUpdatePhase.Modification1);

            // Net updates
            updateSystem.UpdateAt<RoadCompositionPricingSystem>(SystemUpdatePhase.Modification1);
            updateSystem.UpdateAt<TrackCompositionPricingSystem>(SystemUpdatePhase.Modification1);
            updateSystem.UpdateAt<ElectricityLookupPricingSystem>(SystemUpdatePhase.Modification1);
            updateSystem.UpdateAt<WaterLookupPricingSystem>(SystemUpdatePhase.Modification1);

            updateSystem.UpdateAt<ElectricityConnectionDataPricingSystem>(SystemUpdatePhase.Modification1);
            updateSystem.UpdateAt<RoadDataPricingSystem>(SystemUpdatePhase.Modification1);
            updateSystem.UpdateAt<TrackDataPricingSystem>(SystemUpdatePhase.Modification1);
            updateSystem.UpdateAt<WaterPipeConnectionDataPricingSystem>(SystemUpdatePhase.Modification1);

            // Interchange UI updates (must be after net logic systems to use adjusted PlaceableNetComposition)
            updateSystem.UpdateAt<UISubnetPricingSystem>(SystemUpdatePhase.Modification2);

            // Scheduler for debounced price recalculations
            updateSystem.UpdateAt<RecalculationSchedulerSystem>(SystemUpdatePhase.Modification1);
        }

        public void OnDispose()
        {
            LOG.Info(nameof(OnDispose));
            if (Settings != null)
            {
                Settings.UnregisterInOptionsUI();
                Settings = null;
            }
        }

        public static void SchedulePriceRecalculation()
        {
            ScheduledRecalculationTime = Time.unscaledTime + 1f;
            LOG.DebugFormat("Scheduled recalc at time {0}", ScheduledRecalculationTime);
        }
    }
}