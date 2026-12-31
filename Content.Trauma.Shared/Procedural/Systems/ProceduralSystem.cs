using Content.Shared.EntityEffects;
using Content.Trauma.Shared.Procedural.Components;
using Content.Trauma.Shared.Procedural.Regions;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Random;
using Robust.Shared.Threading;
using Robust.Shared.Timing;

namespace Content.Trauma.Shared.Procedural.Systems;

/// <summary>
/// Handles procedural generation of entities and features.
/// Instead of generating everything all at once, layouts of large <see cref="Region"/>s are precalculated,
/// and small parts called <see cref="Chunk"/>s are generated dynamically when a player comes close.
/// <para>
/// Useful both for infinite dimensions and for large in-world structures.
/// </para>
/// </summary>
public sealed partial class ProceduralSystem : EntitySystem
{
    [Dependency] private INetManager _net = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private IParallelManager _parallel = default!;
    [Dependency] private SharedTransformSystem _xform = default!;
    [Dependency] private SharedMapSystem _map = default!;
    [Dependency] private SharedEntityEffectsSystem _effects = default!;

    [Dependency] private EntityQuery<ProceduralGridComponent> _proceduralGridQuery;
    [Dependency] private EntityQuery<ProceduralRegionComponent> _proceduralRegionQuery;
    [Dependency] private EntityQuery<ProceduralChunkComponent> _proceduralChunkQuery;

    private GenerateRegionsJob _regionsJob;

    /// <summary>
    /// Dictionary cache for all loading areas on all maps.
    /// </summary>
    private readonly Dictionary<MapId, List<Box2>> _loadAreasCache = new();

    private readonly HashSet<Vector2i> _regionPosCache = new();

    private Vector2i[] _regionPosArray = [];

    private Region[] _regionCache = [];

    /// <summary>
    /// Maximum time that can be spent on procedural loading.
    /// </summary>
    private TimeSpan _maxChunkProcessTime = TimeSpan.FromMilliseconds(30);

    public override void Initialize()
    {
        base.Initialize();
        _regionsJob = new GenerateRegionsJob();
    }

    // TODO PROCEDURAL FUTURE:
    // - Add support for chunk unloading
    // - Reduce the real loading radius to somewhat bigger than the interaction range, and load the rest client-only
    // (requires predicted spawning V2 or even a specific engine PR to allow that)
    // - Optimizations for tile spawning
    // Currently there are too many entities and tile changes made at once which are server-only,
    // then networks everything one-by-one. Instead it's better to send the seed and generate everything on the client deterministically.
    // This is a fundamental flaw that makes procedural generation very slow.
    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_net.IsClient)
            return;

        // TODO PROCEDURAL:
        // Consider not recalculating the chunks that have to be loaded
        // This requires a deep rethinking and reorganization of the code below

        // Find all players on all maps and get their center positions and loading areas.
        _loadAreasCache.Clear();
        foreach (var area in _loadAreasCache.Values)
        {
            area.Clear();
        }

        CalculateLoadBoxes(_loadAreasCache);

        // Get all regions and chunks that have to be generated based on which areas are currently loaded.
        var gridQuery = EntityQueryEnumerator<ProceduralGridComponent, MapGridComponent, TransformComponent>();
        while (gridQuery.MoveNext(out var gridUid, out var gridComp, out var mapGridComp, out var gridXform))
        {
            if (!_loadAreasCache.TryGetValue(gridXform.MapID, out var loaders))
                continue; // No active loaders on the map

            GenerateRegions((gridUid, gridComp, mapGridComp), loaders);
            GenerateChunks((gridUid, gridComp, mapGridComp), loaders);
        }
    }

    // TODO PROCEDURAL (TODO PERSISTENCE):
    // Need to exclude procedurally generated entities from game saves that didn't change their state after creation.
    // This requires some way of change detection, for example when the entity sends its state to clients at least once.
    // Required for persistence support in the FutureTM.

    private void CalculateLoadBoxes(Dictionary<MapId, List<Box2>> loadAreas)
    {
        var playerQuery = EntityQueryEnumerator<ProceduralLoaderComponent, TransformComponent>();
        while (playerQuery.MoveNext(out _, out var loaderComp, out var playerXform))
        {
            if (!loadAreas.ContainsKey(playerXform.MapID))
                loadAreas.TryAdd(playerXform.MapID, new List<Box2>());

            loadAreas[playerXform.MapID]
                .Add(Box2.CenteredAround(
                        _xform.GetWorldPosition(playerXform),
                        new Vector2(loaderComp.Range)));
        }
    }
}
