namespace MalungaApp.Engineering.Geometry;

public static class FloorPlanValidator
{
    public static IReadOnlyList<string> Validate(FloorPlan plan)
    {
        var errors = new List<string>();

        if (plan is null)
        {
            errors.Add("Floor plan is missing.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(plan.Name))
            errors.Add("Floor plan name is required.");

        if (plan.Walls is null || plan.Walls.Count == 0)
        {
            errors.Add("At least one wall is required.");
            return errors;
        }

        var wallIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var openingIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var wall in plan.Walls)
        {
            if (wall is null)
            {
                errors.Add("A wall entry is missing.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(wall.Id))
                errors.Add("Every wall needs an ID.");
            else if (!wallIds.Add(wall.Id))
                errors.Add($"Duplicate wall ID: {wall.Id}");

            if (wall.Start is null || wall.End is null)
            {
                errors.Add($"Wall {wall.Id} has a missing endpoint.");
                continue;
            }

            if (wall.Start == wall.End)
                errors.Add($"Wall {wall.Id} has zero length.");

            if (wall.ThicknessMetres <= 0)
                errors.Add($"Wall {wall.Id} must have positive thickness.");

            if (wall.HeightMetres <= 0)
                errors.Add($"Wall {wall.Id} must have positive height.");

            double dx = (double)wall.End.XMetres - (double)wall.Start.XMetres;
            double dy = (double)wall.End.YMetres - (double)wall.Start.YMetres;
            double wallLength = Math.Sqrt(dx * dx + dy * dy);

            if (wall.Openings is null)
                continue;

            var openingRanges = new List<(double Start, double End, string Id)>();

            foreach (var opening in wall.Openings)
            {
                if (opening is null)
                {
                    errors.Add($"Wall {wall.Id} contains a missing opening.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(opening.Id))
                    errors.Add($"An opening in wall {wall.Id} needs an ID.");
                else if (!openingIds.Add(opening.Id))
                    errors.Add($"Duplicate opening ID: {opening.Id}");

                if (!Enum.IsDefined(opening.Type))
                    errors.Add($"Opening {opening.Id} has an invalid type.");

                if (opening.OffsetFromWallStartMetres < 0)
                    errors.Add($"Opening {opening.Id} has a negative offset.");

                if (opening.WidthMetres <= 0)
                    errors.Add($"Opening {opening.Id} must have positive width.");

                if (opening.HeightMetres <= 0)
                    errors.Add($"Opening {opening.Id} must have positive height.");

                if (opening.SillHeightMetres < 0)
                    errors.Add($"Opening {opening.Id} has a negative sill height.");

                double start = (double)opening.OffsetFromWallStartMetres;
                double width = (double)opening.WidthMetres;
                double end = start + width;

                if (start >= 0 && width > 0)
                {
                    if (end > wallLength)
                        errors.Add($"Opening {opening.Id} extends beyond wall {wall.Id}.");

                    openingRanges.Add((start, end, opening.Id));
                }

                double sill = (double)opening.SillHeightMetres;
                double height = (double)opening.HeightMetres;

                if (height > 0 && sill >= 0 &&
                    sill + height > (double)wall.HeightMetres)
                {
                    errors.Add($"Opening {opening.Id} extends above wall {wall.Id}.");
                }
            }

            openingRanges.Sort((a, b) => a.Start.CompareTo(b.Start));

            double furthestEnd = double.NegativeInfinity;

            foreach (var range in openingRanges)
            {
                if (range.Start < furthestEnd)
                {
                    errors.Add(
                        $"Opening {range.Id} overlaps another opening on wall {wall.Id}.");
                }

                if (range.End > furthestEnd)
                {
                    furthestEnd = range.End;
                }
            }
        }

        return errors;
    }
}
