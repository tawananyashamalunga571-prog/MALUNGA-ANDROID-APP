namespace MalungaApp.Engineering.Geometry;

public sealed record WallMeasurement(
    string WallId,
    decimal LengthMetres,
    decimal GrossAreaSquareMetres,
    decimal OpeningAreaSquareMetres,
    decimal NetAreaSquareMetres);

public sealed record FloorPlanMeasurement(
    decimal TotalWallLengthMetres,
    decimal TotalGrossAreaSquareMetres,
    decimal TotalOpeningAreaSquareMetres,
    decimal TotalNetAreaSquareMetres,
    IReadOnlyList<WallMeasurement> Walls);

public static class WallMeasurementCalculator
{
    public static FloorPlanMeasurement Calculate(FloorPlan plan)
    {
        var errors = FloorPlanValidator.Validate(plan);

        if (errors.Count > 0)
        {
            throw new ArgumentException(
                "Invalid floor plan: " + string.Join(" ", errors));
        }

        var measurements = new List<WallMeasurement>();

        foreach (var wall in plan.Walls)
        {
            decimal dx = wall.End.XMetres - wall.Start.XMetres;
            decimal dy = wall.End.YMetres - wall.Start.YMetres;

            decimal length = decimal.Round(
                (decimal)Math.Sqrt((double)(dx * dx + dy * dy)),
                6,
                MidpointRounding.AwayFromZero);

            decimal grossArea = length * wall.HeightMetres;

            decimal openingArea = wall.Openings is null
                ? 0m
                : wall.Openings.Sum(
                    opening => opening.WidthMetres * opening.HeightMetres);

            decimal netArea = grossArea - openingArea;

            if (netArea < 0)
            {
                throw new ArgumentException(
                    $"Openings exceed the wall area for wall {wall.Id}.");
            }

            measurements.Add(new WallMeasurement(
                wall.Id,
                length,
                grossArea,
                openingArea,
                netArea));
        }

        return new FloorPlanMeasurement(
            measurements.Sum(wall => wall.LengthMetres),
            measurements.Sum(wall => wall.GrossAreaSquareMetres),
            measurements.Sum(wall => wall.OpeningAreaSquareMetres),
            measurements.Sum(wall => wall.NetAreaSquareMetres),
            measurements);
    }
}
