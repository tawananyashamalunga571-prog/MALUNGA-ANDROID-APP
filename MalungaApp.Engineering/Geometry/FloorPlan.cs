namespace MalungaApp.Engineering.Geometry;

public sealed record FloorPlan(
    string Name,
    IReadOnlyList<WallSegment> Walls);
