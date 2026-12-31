using Content.Shared.EntityEffects;
using Content.Trauma.Shared.EntityFeatures;
using Content.Trauma.Shared.EntityFeatures.Contexts;
using Content.Trauma.Shared.EntityFeatures.Features;
using Content.Trauma.Shared.Procedural.Components;
using Content.Trauma.Shared.Procedural.Systems;
using Robust.Shared.Map.Components;

namespace Content.Trauma.Shared.Procedural.Effects;

/// <summary>
/// Procedural effect that spawns a feature in a chunk context.
/// </summary>
public sealed partial class ChunkFeature : EntityEffectBase<ChunkFeature>
{
    [DataField(required: true)]
    public Feature Feature;
}

public sealed partial class ChunkFeatureEffectSystem : EntityEffectSystem<ProceduralChunkComponent, ChunkFeature>
{
    [Dependency] private SharedMapSystem _map = default!;
    [Dependency] private ProceduralSystem _procedural = default!;
    [Dependency] private FeatureSystem _features = default!;

    [Dependency] private EntityQuery<MapGridComponent> _gridQuery;

    protected override void Effect(Entity<ProceduralChunkComponent> ent, ref EntityEffectEvent<ChunkFeature> args)
    {
        if (!_gridQuery.TryComp(ent.Comp.GridOwner, out var gridComp)
            || !_procedural.TryGetDeterministicRandom(ent.Comp.GridOwner, out var random)
            || !_procedural.TryGetRegion(ent.AsNullable(), out var region))
            return;

        var coords = _map.GridTileToLocal(ent.Comp.GridOwner.Value, gridComp, region.GridIndices).Offset(ent.Comp.ChunkData.Position);
        _features.SpawnFeature(args.Effect.Feature, coords, new ChunkFeatureContext(ent.Comp.ChunkData), random);
    }
}
