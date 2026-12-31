using System.Diagnostics.CodeAnalysis;
using Content.Trauma.Common.Utilities;
using Content.Trauma.Shared.Procedural.Components;
using Content.Trauma.Shared.Procedural.Prototypes;
using Content.Trauma.Shared.Procedural.Regions;
using JetBrains.Annotations;

namespace Content.Trauma.Shared.Procedural.Systems;

public sealed partial class ProceduralSystem
{
    [PublicAPI]
    public void EnsureProcedural(EntityUid grid, ProtoId<ProceduralConfigPrototype> config)
    {
        EnsureProcedural(grid, ProtoMan.Index(config).Config);
    }

    [PublicAPI]
    public void EnsureProcedural(EntityUid grid, ProceduralConfig config)
    {
        var comp = EnsureComp<ProceduralGridComponent>(grid);
        comp.Config = config;
        comp.Random = new DeterministicRandom(config.Seed ?? (ulong) _random.NextLong());
    }

    [PublicAPI]
    public bool TryGetDeterministicRandom(
        [NotNullWhen(true)] Entity<ProceduralGridComponent?>? grid,
        [NotNullWhen(true)] out DeterministicRandom? random)
    {
        random = null;
        if (grid == null)
            return false;

        var gridEnt = grid.Value;
        if (!_proceduralGridQuery.Resolve(gridEnt.Owner, ref gridEnt.Comp))
            return false;

        random = gridEnt.Comp.Random;
        return true;
    }

    [PublicAPI]
    public bool TryGetRegion(
        [NotNullWhen(true)] Entity<ProceduralChunkComponent?>? grid,
        [NotNullWhen(true)] out Region? region)
    {
        region = null;
        if (grid == null)
            return false;

        var gridEnt = grid.Value;
        if (!_proceduralChunkQuery.Resolve(gridEnt.Owner, ref gridEnt.Comp)
            || !_proceduralRegionQuery.TryComp(gridEnt.Comp.RegionOwner, out var regionComp))
            return false;

        region = regionComp.RegionData;
        return true;
    }
}
