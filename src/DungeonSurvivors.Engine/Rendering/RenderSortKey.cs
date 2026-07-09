namespace DungeonSurvivors.Engine.Rendering;

/// <summary>
/// Packs draw ordering into a single 64-bit key so the render queue can order a
/// whole frame with one numeric sort instead of a delegate comparator.
///
/// Layout (high → low bits):
///   [ 16 bits layer ][ 32 bits depth ][ 16 bits sequence ]
///
/// - layer    coarse painter's-order band (e.g. background/entities/UI constants).
///            Higher = drawn later / on top.
/// - depth    intra-layer ordering, typically the world Y of a sprite's "feet"
///            so entities lower on screen draw on top. Order-preserving encoding
///            (see <see cref="EncodeDepth"/>), so ascending key == ascending Y.
/// - sequence per-frame insertion index; a stable tiebreak for identical
///            layer+depth. Wraps past 65535 items/frame — harmless, since it only
///            disambiguates draws that already overlap at the same layer & depth.
///
/// This type is the single source of truth for the ordering layout. When the
/// queue later moves to per-layer buckets, only the layer field's role changes;
/// the depth/sequence packing stays identical.
/// </summary>
internal static class RenderSortKey
{
    private const int SequenceBits = 16;
    private const int DepthBits = 32;

    private const int DepthShift = SequenceBits;             // 16
    private const int LayerShift = SequenceBits + DepthBits; // 48

    public static ulong Create(int layer, float depth, int sequence) =>
        ((ulong)(ushort)layer << LayerShift)
        | ((ulong)EncodeDepth(depth) << DepthShift)
        | (ushort)sequence;

    /// <summary>
    /// Maps a float onto a uint whose unsigned ordering matches the float's
    /// ascending numeric ordering (negatives, zero and positives all included).
    /// Classic IEEE-754 monotonic transform: flip every bit for negatives, flip
    /// only the sign bit for non-negatives.
    /// </summary>
    private static uint EncodeDepth(float depth)
    {
        uint bits = (uint)BitConverter.SingleToInt32Bits(depth);
        uint mask = (uint)((int)bits >> 31) | 0x8000_0000u;
        return bits ^ mask;
    }
}
