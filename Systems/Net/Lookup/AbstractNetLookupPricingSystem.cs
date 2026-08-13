using Game;
using Game.Prefabs;
using PriceAdjuster.Components;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace PriceAdjuster.Systems.Net.Lookup
{
    /// <summary>
    ///     This class serves as template for modifying the pricing of net compositions by using buffer lookup
    ///     to find all references to the prefab.
    ///     If there is component on the composition to identify it by type, use the Composition system.
    ///
    ///     These systems will affect the pricing used in the simulation & net building.
    /// </summary>
    public abstract partial class AbstractNetLookupPricingSystem<T> : GameSystemBase
        where T : unmanaged, IComponentData
    {
        private EntityQuery _prefabQuery;
        private BufferLookup<NetGeometryComposition> _compositionLookup;

        protected abstract float PriceCoefficient(T detailData);

        protected abstract float UpkeepCoefficient(T detailData);

        protected override void OnCreate()
        {
            base.OnCreate();

            _prefabQuery = GetEntityQuery(
                ComponentType.ReadOnly<T>(),
                ComponentType.ReadOnly<NetGeometryComposition>()
            );

            _compositionLookup = GetBufferLookup<NetGeometryComposition>(true);

            RequireAnyForUpdate(_prefabQuery);
        }

        protected override void OnUpdate()
        {
            _compositionLookup.Update(this);

            var entities = _prefabQuery.ToEntityArray(Allocator.Temp);
            var detailData = _prefabQuery.ToComponentDataArray<T>(Allocator.Temp);

            var initializedEntities = 0;
            var recalculatedEntities = 0;

            for (var i = 0; i < entities.Length; i++)
            {
                var priceCoef = PriceCoefficient(detailData[i]);
                var upkeepCoef = UpkeepCoefficient(detailData[i]);

                var compositions = _compositionLookup[entities[i]];

                for (var j = 0; j < compositions.Length; j++)
                {
                    var compEntity = compositions[j].m_Composition;

                    if (!EntityManager.Exists(compEntity))
                        continue;
                    if (!EntityManager.HasComponent<PlaceableNetComposition>(compEntity))
                        continue;

                    var placeable = EntityManager.GetComponentData<PlaceableNetComposition>(compEntity);

                    if (!EntityManager.HasComponent<OriginalPlaceableNetProps>(compEntity))
                    {
                        var originals = new OriginalPlaceableNetProps(
                            placeable.m_ConstructionCost,
                            placeable.m_UpkeepCost
                        );
                        EntityManager.AddComponentData(compEntity, originals);

                        placeable.m_ConstructionCost = (uint)Mathf.Clamp(
                            originals.OriginalPrice * priceCoef, 0, uint.MaxValue
                        );
                        placeable.m_UpkeepCost = originals.OriginalUpkeep * upkeepCoef;
                        EntityManager.SetComponentData(compEntity, placeable);

                        Mod.LOG.DebugFormat(
                            "{0} composition initialized: price {1} -> {2}, upkeep {3} -> {4}", typeof(T).Name,
                            originals.OriginalPrice, placeable.m_ConstructionCost, originals.OriginalUpkeep,
                            placeable.m_UpkeepCost);
                        initializedEntities++;
                    }
                    else if (EntityManager.HasComponent<ScheduledPriceRecalculation>(compEntity))
                    {
                        var originals = EntityManager.GetComponentData<OriginalPlaceableNetProps>(compEntity);

                        placeable.m_ConstructionCost = (uint)Mathf.Clamp(
                            originals.OriginalPrice * priceCoef, 0, uint.MaxValue
                        );
                        placeable.m_UpkeepCost = originals.OriginalUpkeep * upkeepCoef;
                        EntityManager.SetComponentData(compEntity, placeable);

                        EntityManager.RemoveComponent<ScheduledPriceRecalculation>(compEntity);

                        Mod.LOG.DebugFormat(
                            "{0} composition recalculated: price {1} -> {2}, upkeep {3} -> {4}", typeof(T).Name,
                            originals.OriginalPrice, placeable.m_ConstructionCost, originals.OriginalUpkeep,
                            placeable.m_UpkeepCost);
                        recalculatedEntities++;
                    }
                }
            }

            entities.Dispose();
            detailData.Dispose();

            if (initializedEntities > 0)
                Mod.LOG.InfoFormat("Found {0} {1} entities to be initialized!", initializedEntities, typeof(T).Name);
            
            if (recalculatedEntities > 0)
                Mod.LOG.InfoFormat("Found {0} {1} entities to be updated!", recalculatedEntities, typeof(T).Name);
        }

        public override int GetUpdateInterval(SystemUpdatePhase phase)
        {
            return 2048;
        }
    }
}
