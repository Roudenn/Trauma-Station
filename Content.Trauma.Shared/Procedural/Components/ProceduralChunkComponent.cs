using Content.Shared.EntityEffects;
using Content.Trauma.Shared.Procedural.Regions;

namespace Content.Trauma.Shared.Procedural.Components;

/// <summary>
/// Component added to every chunk entity of the generated dungeon.
/// The entity with this component is spawned pre-emptively when a region was fully prepared,
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class ProceduralChunkComponent : Component
{
    /// <summary>
    /// Effects that will be applied when this chunk is loaded.
    /// </summary>
    [DataField]
    public List<EntityEffect>? Effects;

    /// <summary>
    /// Owning grid of this chunk.
    /// </summary>
    [DataField]
    public EntityUid? GridOwner;

    /// <summary>
    /// Owning region of this chunk.
    /// </summary>
    [DataField]
    public EntityUid? RegionOwner;

    /// <summary>
    /// Data about the chunk's shape and position on the grid.
    /// </summary>
    /// <remarks>
    /// Networked for future purposes
    /// to predict the spawning and reduce PVS load from new entities.
    /// </remarks>
    [DataField, AutoNetworkedField]
    public Chunk ChunkData;
}
