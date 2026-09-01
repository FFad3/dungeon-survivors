using System.Numerics;

namespace DungeonSurvivors.Engine.Physics;

/// <summary>
/// Uniform grid that narrows 'every body against every body' down to 'every body
/// against its neighbours'.
/// </summary>
/// <remarks>
/// Backed by flat arrays and a counting sort rather than a dictionary of lists:
/// one pass to count, one to prefix-sum, one to scatter. No hashing, no per-cell
/// allocation, and every cell is a contiguous slice of one shared array.
///
/// Cell size is twice the largest radius, so two overlapping circles can never be
/// more than one cell apart on either axis — that is what makes checking only the
/// neighbouring cells correct rather than merely likely. It is also the structure's
/// weak spot: one oversized body coarsens the grid for everyone.
///
/// The grid spans the bodies' bounding box. A single body flung far away would
/// inflate the cell count, so the size is capped and the cells grow instead.
/// </remarks>
internal sealed class BroadPhaseGrid
{
    /// The four neighbours in one direction only. Their opposites are covered when
    /// the other cell takes its turn, so every adjacent pair is visited exactly once
    /// and nothing has to be de-duplicated afterwards.
    private static readonly (int X, int Y)[] ForwardNeighbours = [(1, 0), (-1, 1), (0, 1), (1, 1)];

    private const int MaxCells = 1 << 20;

    private int[] _cellOf = [];      // [bodyCount] linear cell per body
    private int[] _cellStart = [];   // [cellCount + 1] prefix-sum offsets
    private int[] _cursor = [];      // [cellCount] counts, then write cursors
    private int[] _sorted = [];      // [bodyCount] body indices grouped by cell
    private int[] _occupied = [];    // [<= cellCount] non-empty cells, first-touched order
    private int _occupiedCount;

    private int _columns;
    private int _rows;
    private int _originX;
    private int _originY;

    public ReadOnlySpan<int> OccupiedCells => _occupied.AsSpan(0, _occupiedCount);

    public ReadOnlySpan<int> BodiesIn(int cell)
        => _sorted.AsSpan(_cellStart[cell], _cellStart[cell + 1] - _cellStart[cell]);

    public bool TryNeighbour(int cell, int offsetX, int offsetY, out int neighbour)
    {
        var column = cell % _columns + offsetX;
        var row = cell / _columns + offsetY;

        if ((uint)column >= (uint)_columns || (uint)row >= (uint)_rows)
        {
            neighbour = -1;
            return false;
        }

        neighbour = column + row * _columns;
        return true;
    }

    public static ReadOnlySpan<(int X, int Y)> Neighbours => ForwardNeighbours;

    public void Build(ReadOnlySpan<Vector2> positions, ReadOnlySpan<float> radii)
    {
        _occupiedCount = 0;
        _columns = 0;
        _rows = 0;

        if (positions.IsEmpty)
            return;

        var cellSize = CellSizeFor(radii);
        Grow(ref _cellOf, positions.Length);
        Grow(ref _sorted, positions.Length);

        var cellCount = Layout(positions, ref cellSize);

        Grow(ref _cellStart, cellCount + 1);
        Grow(ref _cursor, cellCount);
        Grow(ref _occupied, cellCount);
        Array.Clear(_cursor, 0, cellCount);

        Count(positions, cellSize);
        PrefixSum(cellCount);
        Scatter(positions.Length);
    }

    /// Fits the grid to the bodies' bounding box, coarsening the cells until the
    /// cell count is bounded. Returns the resulting cell count.
    private int Layout(ReadOnlySpan<Vector2> positions, ref float cellSize)
    {
        while (true)
        {
            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;

            foreach (var position in positions)
            {
                if (position.X < minX) minX = position.X;
                if (position.Y < minY) minY = position.Y;
                if (position.X > maxX) maxX = position.X;
                if (position.Y > maxY) maxY = position.Y;
            }

            _originX = (int)MathF.Floor(minX / cellSize);
            _originY = (int)MathF.Floor(minY / cellSize);

            _columns = (int)MathF.Floor(maxX / cellSize) - _originX + 1;
            _rows = (int)MathF.Floor(maxY / cellSize) - _originY + 1;

            var cellCount = (long)_columns * _rows;

            if (cellCount <= MaxCells)
                return (int)cellCount;

            // Outlier stretched the box. Doubling the cells shrinks the grid
            // quadratically, so this settles after a handful of rounds.
            cellSize *= 2f;
        }
    }

    private void Count(ReadOnlySpan<Vector2> positions, float cellSize)
    {
        for (var i = 0; i < positions.Length; i++)
        {
            var column = (int)MathF.Floor(positions[i].X / cellSize) - _originX;
            var row = (int)MathF.Floor(positions[i].Y / cellSize) - _originY;
            var cell = column + row * _columns;

            _cellOf[i] = cell;

            if (_cursor[cell]++ == 0)
                _occupied[_occupiedCount++] = cell;
        }
    }

    private void PrefixSum(int cellCount)
    {
        var offset = 0;

        for (var cell = 0; cell < cellCount; cell++)
        {
            var count = _cursor[cell];
            _cellStart[cell] = offset;
            _cursor[cell] = offset;
            offset += count;
        }

        _cellStart[cellCount] = offset;
    }

    private void Scatter(int bodyCount)
    {
        for (var i = 0; i < bodyCount; i++)
            _sorted[_cursor[_cellOf[i]]++] = i;
    }

    private static float CellSizeFor(ReadOnlySpan<float> radii)
    {
        var largest = 0f;

        foreach (var radius in radii)
            if (radius > largest)
                largest = radius;

        // Zero-radius bodies never collide, but they still have to land in a cell.
        return largest > 0f ? largest * 2f : 1f;
    }

    private static void Grow(ref int[] array, int required)
    {
        if (array.Length < required)
            array = new int[Math.Max(required, array.Length * 2)];
    }
}
