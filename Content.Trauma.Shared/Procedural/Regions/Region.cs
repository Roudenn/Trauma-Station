namespace Content.Trauma.Shared.Procedural.Regions;

/// <summary>
/// Regions are "large chunks", areas that contain a fixed amount of smaller chunks.
/// This struct contains basic information about the Chunk layout on a large area,
/// which allows to create large open spaces that feel logical.
/// </summary>
[DataDefinition, Serializable, NetSerializable]
public sealed partial class Region(Chunk[] chunks, Vector2i gridIndices, Vector2i bounds)
{
    [DataField]
    public Vector2i GridIndices = gridIndices;

    [DataField]
    public Vector2i Bounds = bounds;

    /// <summary>
    ///
    /// </summary>
    [DataField]
    public Chunk[] Chunks = chunks;

    /// <summary>
    /// Entity that owns this region.
    /// </summary>
    [NonSerialized]
    public EntityUid RegionEnt;
}
