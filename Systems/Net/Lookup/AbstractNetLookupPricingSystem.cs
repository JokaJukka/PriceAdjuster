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
        private EntityQuery m_PrefabQuery;
        private BufferLookup<NetGeometryComposition> m_GeometryCompositions;

        protected abstract float PriceCoefficient(T detailData);

        protected abstract float UpkeepCoefficient(T detailData);

        protected override void OnCreate()
        {
            base.OnCreate();

            m_PrefabQuery = GetEntityQuery(
                ComponentType.ReadOnly<T>(),
                ComponentType.ReadOnly<NetGeometryComposition>()
            );

            m_GeometryCompositions = GetBufferLookup<NetGeometryComposition>(true);

            RequireAnyForUpdate(m_PrefabQuery);
        }

        protected override void OnUpdate()
        {
            m_GeometryCompositions.Update(this);

            var entities = m_PrefabQuery.ToEntityArray(Allocator.Temp);
            var detailData = m_PrefabQuery.ToComponentDataArray<T>(Allocator.Temp);

            if (entities.Length > 0)
                Mod.log.Info($"Processing {entities.Length} {typeof(T).Name} prefab entities");

            for (var i = 0; i < entities.Length; i++)
            {
                var priceCoef = PriceCoefficient(detailData[i]);
                var upkeepCoef = UpkeepCoefficient(detailData[i]);

                var compositions = m_GeometryCompositions[entities[i]];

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

                        Mod.log.Debug(
                            $"{typeof(T).Name} composition initialized: price {originals.OriginalPrice} -> {placeable.m_ConstructionCost}, upkeep {originals.OriginalUpkeep} -> {placeable.m_UpkeepCost}");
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

                        Mod.log.Debug(
                            $"{typeof(T).Name} composition recalculated: price {originals.OriginalPrice} -> {placeable.m_ConstructionCost}, upkeep {originals.OriginalUpkeep} -> {placeable.m_UpkeepCost}");
                    }
                }
            }

            entities.Dispose();
            detailData.Dispose();
        }

        public override int GetUpdateInterval(SystemUpdatePhase phase)
        {
            return 2048;
        }
    }
}
