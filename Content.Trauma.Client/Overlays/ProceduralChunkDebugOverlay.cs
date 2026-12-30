using Content.Trauma.Shared.Procedural.Components;
using Robust.Shared.Enums;

namespace Content.Trauma.Client.Overlays;

/// <summary>
/// Draws procedural chunks with their boundaries and origins.
/// </summary>
public sealed class ProceduralChunkDebugOverlay : Overlay
{
    private readonly IEntityManager _entityManager;
    private readonly IEyeManager _eyeManager;
    private readonly SharedTransformSystem _xform;

    public override OverlaySpace Space => OverlaySpace.WorldSpaceEntities;

    public ProceduralChunkDebugOverlay(IEntityManager entityManager, IEyeManager eyeManager, SharedTransformSystem transformSystem)
    {
        _entityManager = entityManager;
        _eyeManager = eyeManager;
        _xform = transformSystem;
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        var viewport = _eyeManager.GetWorldViewport();
        var query = _entityManager.EntityQueryEnumerator<ProceduralChunkComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var chunk, out var xform))
        {
            var worldPos = _xform.GetMapCoordinates(uid, xform);
            var worldAABB = Box2.CenteredAround(worldPos.Position, chunk.ChunkData.Bounds.Size);
            if (!viewport.Intersects(worldAABB))
                continue;

            // Chunk coverage area
            args.WorldHandle.DrawRect(worldAABB, Color.White.WithAlpha(0.2f));
            // Chunk origin
            args.WorldHandle.DrawCircle(worldPos.Position, 0.25f, Color.Pink);
            // Chunk border
            args.WorldHandle.DrawRect(worldAABB.Enlarged(-0.05f), Color.DarkViolet, false);
        }
    }
}
