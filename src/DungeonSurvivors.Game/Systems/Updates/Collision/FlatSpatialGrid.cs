using System;
using System.Collections.Generic;

namespace DungeonSurvivors.Game.Systems.Updates.Collision;

/// <summary>
/// Broad-phase uniform grid backed by flat arrays (counting sort), not a dictionary of
/// per-cell lists. Each frame it fits a grid to the bodies' bounding box, buckets them by
/// cell into one contiguous index array, and exposes each cell as a <see cref="ReadOnlySpan{Int32}"/>
/// slice. No hashing, no pointer chasing, no per-cell allocation — cache-friendly and
/// allocation-free in steady state (arrays only grow).
/// </summary>
/// <remarks>
/// Cell size is the largest body diameter, so any two overlapping circles are at most one
/// cell apart on each axis. Assumes the bodies stay reasonably clustered (a survivors swarm
/// around the player): the cell array is sized to their bounding box, so flinging a body to
/// the far edge of the world inflates it. Mixed-size bodies (a huge boss) also bloat the
/// cell size — that is the point where a hierarchical grid would take over.
/// </remarks>
public sealed class FlatSpatialGrid
{
    private int[] _cellStart = Array.Empty<int>();  // [cellCount + 1] prefix-sum offsets
    private int[] _cursor = Array.Empty<int>();      // [cellCount] scratch: counts, then write cursor
    private int[] _sorted = Array.Empty<int>();      // [bodyCount] body indices grouped by cell
    private int[] _cellOf = Array.Empty<int>();      // [bodyCount] linear cell per body
    private int[] _cellX = Array.Empty<int>();       // [bodyCount] cell coords, cached between passes
    private int[] _cellY = Array.Empty<int>();
    private readonly List<int> _occupied = new();    // linear indices of non-empty cells

    private int _cols;
    private int _rows;
    private int _originX;
    private int _originY;
    private float _cellSize = 1f;

    /// Non-empty cells (linear indices) in first-touched order — walk these to visit
    /// every body exactly once.
    public List<int> OccupiedCells => _occupied;

    public void Build(ReadOnlySpan<Body> bodies)
    {
        _occupied.Clear();
        var n = bodies.Length;
        if (n == 0)
        {
            _cols = _rows = 0;
            return;
        }

        _cellSize = CellSizeFor(bodies);
        EnsureLength(ref _cellX, n);
        EnsureLength(ref _cellY, n);
        EnsureLength(ref _cellOf, n);
        EnsureLength(ref _sorted, n);

        var (minX, minY) = LocateCells(bodies);
        _originX = minX;
        _originY = minY;

        var cellCount = _cols * _rows;
        EnsureLength(ref _cellStart, cellCount + 1);
        EnsureLength(ref _cursor, cellCount);
        Array.Clear(_cursor, 0, cellCount);

        CountAndMarkOccupied(n);
        PrefixSum(cellCount);
        Scatter(n);
    }

    /// The body indices bucketed into one cell, as a slice of the shared sorted array.
    public ReadOnlySpan<int> BodiesInCell(int linear)
        => _sorted.AsSpan(_cellStart[linear], _cellStart[linear + 1] - _cellStart[linear]);

    public (int Col, int Row) CoordsOf(int linear) => (linear % _cols, linear / _cols);

    /// World-space size of one cell (side length). Diagnostics / debug rendering.
    public float CellSize => _cellSize;

    /// World-space top-left of the whole grid (its bounding box). Diagnostics.
    public (float X, float Y) WorldOrigin => (_originX * _cellSize, _originY * _cellSize);

    /// World-space top-left corner and side length of one cell. Diagnostics.
    public (float X, float Y, float Size) CellRect(int linear)
    {
        var (col, row) = CoordsOf(linear);
        return ((_originX + col) * _cellSize, (_originY + row) * _cellSize, _cellSize);
    }

    public bool TryLinear(int col, int row, out int linear)
    {
        if ((uint)col >= (uint)_cols || (uint)row >= (uint)_rows)
        {
            linear = -1;
            return false;
        }

        linear = col + row * _cols;
        return true;
    }

    /// Cache each body's cell coords and return the bounding-box minimum; also fills
    /// <see cref="_cols"/>/<see cref="_rows"/>.
    private (int MinX, int MinY) LocateCells(ReadOnlySpan<Body> bodies)
    {
        int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;
        for (int i = 0; i < bodies.Length; i++)
        {
            var cx = (int)MathF.Floor(bodies[i].Position.X / _cellSize);
            var cy = (int)MathF.Floor(bodies[i].Position.Y / _cellSize);
            _cellX[i] = cx;
            _cellY[i] = cy;

            if (cx < minX) minX = cx;
            if (cy < minY) minY = cy;
            if (cx > maxX) maxX = cx;
            if (cy > maxY) maxY = cy;
        }

        _cols = maxX - minX + 1;
        _rows = maxY - minY + 1;
        return (minX, minY);
    }

    private void CountAndMarkOccupied(int n)
    {
        for (int i = 0; i < n; i++)
        {
            var linear = (_cellX[i] - _originX) + (_cellY[i] - _originY) * _cols;
            _cellOf[i] = linear;
            if (_cursor[linear]++ == 0)
                _occupied.Add(linear);
        }
    }

    private void PrefixSum(int cellCount)
    {
        var sum = 0;
        for (int c = 0; c < cellCount; c++)
        {
            var count = _cursor[c];
            _cellStart[c] = sum;
            sum += count;
        }

        _cellStart[cellCount] = sum;
    }

    private void Scatter(int n)
    {
        for (int c = 0; c < _cols * _rows; c++)
            _cursor[c] = _cellStart[c];

        for (int i = 0; i < n; i++)
            _sorted[_cursor[_cellOf[i]]++] = i;
    }

    private static float CellSizeFor(ReadOnlySpan<Body> bodies)
    {
        float maxRadius = 0f;
        foreach (var body in bodies)
            if (body.Radius > maxRadius)
                maxRadius = body.Radius;

        var size = maxRadius * 2f;
        return size > 0f ? size : 1f;
    }

    private static void EnsureLength(ref int[] array, int length)
    {
        if (array.Length < length)
            array = new int[Math.Max(length, array.Length * 2)];
    }
}
