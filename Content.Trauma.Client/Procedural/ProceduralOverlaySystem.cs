using Content.Trauma.Client.Overlays;

namespace Content.Trauma.Client.Procedural;

public sealed partial class ProceduralOverlaySystem : EntitySystem
{
    [Dependency] private IOverlayManager _overlayManager = default!;
    [Dependency] private IEyeManager _eyeManager = default!;
    [Dependency] private SharedTransformSystem _xform = default!;

    private ProceduralChunkDebugOverlay _chunkOverlay = default!;
    private ProceduralRegionDebugOverlay _regionOverlay = default!;

    public override void Initialize()
    {
        base.Initialize();
        _chunkOverlay = new ProceduralChunkDebugOverlay(EntityManager, _eyeManager, _xform);
        _regionOverlay = new ProceduralRegionDebugOverlay(EntityManager, _eyeManager, _xform);
    }

    public void ChunkOverlayOn()
    {
        if (_overlayManager.HasOverlay<ProceduralChunkDebugOverlay>())
            return;

        _overlayManager.AddOverlay(_chunkOverlay);
    }

    public void ChunkOverlayOff()
    {
        _overlayManager.RemoveOverlay<ProceduralChunkDebugOverlay>();
    }

    public void RegionOverlayOn()
    {
        if (_overlayManager.HasOverlay<ProceduralRegionDebugOverlay>())
            return;

        _overlayManager.AddOverlay(_regionOverlay);
    }

    public void RegionOverlayOff()
    {
        _overlayManager.RemoveOverlay<ProceduralRegionDebugOverlay>();
    }
}
