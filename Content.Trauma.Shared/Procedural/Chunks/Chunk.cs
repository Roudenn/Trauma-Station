namespace Content.Trauma.Shared.Procedural.Regions;

/// <summary>
/// Chunks are pre-calculated data about which <see cref="Feature"/>s to spawn in bounds of their area.
/// Usually each chunk is a room or a fixed area of open space.
/// <para>
/// Chunks are loaded instantly and on a single thread to be ECS-friendly and ordered.
/// However, there is a limit to how many chunks can be loaded in a single tick.
/// To prevent major lag spikes when going through a procedural grid keep your chunk size small.
/// </para>
/// </summary>
[DataDefinition, Serializable, NetSerializable]
public partial struct Chunk(
    Vector2 position,
    Box2i bounds,
    Box2 gridBounds,
    bool initialized = false) : IEquatable<Chunk>
{
    /// <summary>
    /// Relative position of the chunk inside its region.
    /// This is also chunk's center point
    /// </summary>
    /// <remarks>
    /// Relative means relative.
    /// Do not use this value directly unless you know what you're doing,
    /// or else you'll end up with incorrect generation.
    /// If you ever encounter a bug related to this value being relative,
    /// raise the counter below to warn future developers:
    /// <para>
    /// 5
    /// </para>
    /// </remarks>
    [DataField]
    public Vector2 Position = position;

    /// <summary>
    /// Relative bounds of the chunk inside its region with each corner centered to nearest grid indices.
    /// </summary>
    /// <remarks>
    /// Relative means relative.
    /// Do not use this value directly unless you know what you're doing,
    /// or else you'll end up with incorrect generation.
    /// </remarks>
    [DataField]
    public Box2i Bounds = bounds;

    /// <summary>
    /// Relative bounds of the chunk inside its region.
    /// </summary>
    /// <remarks>
    /// Relative means relative.
    /// Do not use this value directly unless you know what you're doing,
    /// or else you'll end up with incorrect generation.
    /// </remarks>
    [DataField]
    public Box2 GridBounds = gridBounds;

    /// <summary>
    /// Whether the chunk is already spawned in.
    /// </summary>
    [DataField]
    public bool Initialized = initialized;

    [NonSerialized]
    public EntityUid Owner;

    public bool Equals(Chunk other)
    {
        return Position.Equals(other.Position) && Bounds.Equals(other.Bounds) && GridBounds.Equals(other.GridBounds) && Initialized == other.Initialized && Owner.Equals(other.Owner);
    }

    public override bool Equals(object? obj)
    {
        return obj is Chunk other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Position, Bounds, GridBounds, Initialized, Owner);
    }

    public static bool operator ==(Chunk left, Chunk right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Chunk left, Chunk right)
    {
        return !(left == right);
    }
}
