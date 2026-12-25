namespace MalungaApp.Engineering.Geometry;

public sealed record WallSegment(
    string Id,
    PlanPoint Start,
    PlanPoint End,
    decimal ThicknessMetres,
    decimal HeightMetres,
    IReadOnlyList<PlanOpening>? Openings = null);
