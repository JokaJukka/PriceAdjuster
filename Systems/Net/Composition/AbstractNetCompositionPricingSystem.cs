using Game;
using Game.Prefabs;
using PriceAdjuster.Components;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace PriceAdjuster.Systems.Net.Composition
{
    /// <summary>
    ///     This class serves as template for modifying the pricing of references to networks' prefabs by querying entities
    ///     with the correct Composition ECS component.
    ///     If there is no component on the composition to identify it by type, use the Lookup system.
    ///
    ///     These systems will affect the pricing used in the simulation & net building.
    /// </summary>
    public abstract partial class AbstractNetCompositionPricingSystem<T> : GameSystemBase
        where T : unmanaged, IComponentData
    {
        private EntityQuery _initialQuery;
        private EntityQuery _recalcQuery;

        protected abstract float PriceCoefficient(T detailData);

        protected abstract float UpkeepCoefficient(T detailData);

        protected override void OnCreate()
        {
            base.OnCreate();

            _initialQuery = GetEntityQuery(new EntityQueryDesc
            {
                All = new[]
                {
                    ComponentType.ReadWrite<PlaceableNetComposition>(),
                    ComponentType.ReadOnly<T>()
                },
                None = new[] { ComponentType.ReadOnly<OriginalPlaceableNetProps>() }
            });

            _recalcQuery = GetEntityQuery(new EntityQueryDesc
            {
                All = new[]
                {
                    ComponentType.ReadWrite<PlaceableNetComposition>(),
                    ComponentType.ReadOnly<T>(),
                    ComponentType.ReadWrite<ScheduledPriceRecalculation>()
                }
            });

            RequireAnyForUpdate(_initialQuery, _recalcQuery);
        }

        protected override void OnUpdate()
        {
            InitializeNewPrices();
            RecalculatePrices();
        }

        private void InitializeNewPrices()
        {
            var entities = _initialQuery.ToEntityArray(Allocator.Temp);
            var entitiesData = _initialQuery.ToComponentDataArray<PlaceableNetComposition>(Allocator.Temp);
            var entitiesDetailData = _initialQuery.ToComponentDataArray<T>(Allocator.Temp);

            if (entitiesData.Length > 0)
                Mod.LOG.InfoFormat("Found {0} {1} entities to be initialized!", entitiesData.Length, typeof(T).Name);

            for (var i = 0; i < entitiesData.Length; i++)
            {
                var entityData = entitiesData[i];
                var originalPrices =
                    new OriginalPlaceableNetProps(entityData.m_ConstructionCost, entityData.m_UpkeepCost);
                entityData = UpdatePrices(entitiesData[i], originalPrices, entitiesDetailData[i]);

                EntityManager.AddComponentData(entities[i], originalPrices);
                EntityManager.SetComponentData(entities[i], entityData);
            }

            entities.Dispose();
            entitiesData.Dispose();
        }

        private void RecalculatePrices()
        {
            var entities = _recalcQuery.ToEntityArray(Allocator.Temp);
            var entitiesData = _recalcQuery.ToComponentDataArray<PlaceableNetComposition>(Allocator.Temp);
            var entitiesOriginalPrices = _recalcQuery.ToComponentDataArray<OriginalPlaceableNetProps>(Allocator.Temp);
            var entitiesDetailData = _recalcQuery.ToComponentDataArray<T>(Allocator.Temp);

            if (entitiesData.Length > 0)
                Mod.LOG.InfoFormat("Found {0} {1} entities to be updated!", entitiesData.Length, typeof(T).Name);

            for (var i = 0; i < entitiesData.Length; i++)
            {
                var entityData = UpdatePrices(entitiesData[i], entitiesOriginalPrices[i], entitiesDetailData[i]);

                EntityManager.RemoveComponent<ScheduledPriceRecalculation>(entities[i]);
                EntityManager.SetComponentData(entities[i], entityData);
            }

            entities.Dispose();
            entitiesData.Dispose();
        }

        private PlaceableNetComposition UpdatePrices(PlaceableNetComposition entityData,
            OriginalPlaceableNetProps originalPlaceableValues, T detailData)
        {
            var newPrice = originalPlaceableValues.OriginalPrice * PriceCoefficient(detailData);
            entityData.m_ConstructionCost = (uint)Mathf.Clamp(newPrice, 0, uint.MaxValue);

            var newUpkeep = originalPlaceableValues.OriginalUpkeep * UpkeepCoefficient(detailData);
            entityData.m_UpkeepCost = newUpkeep;

            Mod.LOG.DebugFormat("Price: {0} -> {1}; Upkeep: {2} -> {3}", originalPlaceableValues.OriginalPrice,
                newPrice, originalPlaceableValues.OriginalUpkeep, newUpkeep);

            return entityData;
        }

        public override int GetUpdateInterval(SystemUpdatePhase phase)
        {
            return 2048;
        }
    }
}