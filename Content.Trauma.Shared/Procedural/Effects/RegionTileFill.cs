using Content.Shared.EntityEffects;
using Content.Shared.Maps;
using Content.Trauma.Shared.Procedural.Components;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;

namespace Content.Trauma.Shared.Procedural.Effects;

/// <summary>
/// When applied to a region entity, fills everything inside with a specific tile.
/// </summary>
public sealed partial class RegionTileFill : EntityEffectBase<RegionTileFill>
{
    [DataField(required: true)]
    public ProtoId<ContentTileDefinition> Tile;
}

public sealed partial class RegionTileFillEffectSystem : EntityEffectSystem<ProceduralRegionComponent, RegionTileFill>
{
    [Dependency] private SharedMapSystem _map = default!;

    [Dependency] private EntityQuery<MapGridComponent> _gridQuery;

    private readonly List<(Vector2i, Tile)> _cache = new();

    protected override void Effect(Entity<ProceduralRegionComponent> ent, ref EntityEffectEvent<RegionTileFill> args)
    {
        if (!_gridQuery.TryComp(ent.Comp.GridOwner, out var gridComp))
            return;

        _cache.Clear();
        var tile = new Tile(ProtoMan.Index(args.Effect.Tile).TileId);

        foreach (var chunk in ent.Comp.RegionData.Chunks)
        {
            for (int y = 0; y < chunk.Bounds.Height; y++)
            {
                for (int x = 0; x < chunk.Bounds.Height; x++)
                {
                    var pos = _map.TileIndicesFor(
                        ent.Comp.GridOwner,
                        gridComp,
                        _map.GridTileToLocal(ent.Comp.GridOwner, gridComp, new Vector2i(x, y) + ent.Comp.RegionData.GridIndices)
                        .Offset(chunk.Position));
                    _cache.Add((pos, tile));
                }
            }
        }

        _map.SetTiles((ent.Comp.GridOwner, gridComp), _cache);
    }
}
