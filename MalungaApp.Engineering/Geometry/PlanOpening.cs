namespace MalungaApp.Engineering.Geometry;

public sealed record PlanOpening(
    string Id,
    OpeningType Type,
    decimal OffsetFromWallStartMetres,
    decimal WidthMetres,
    decimal HeightMetres,
    decimal SillHeightMetres = 0);
