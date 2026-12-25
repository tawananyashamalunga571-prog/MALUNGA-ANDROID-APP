using MalungaApp.Engineering.Geometry;
using Xunit;

namespace MalungaApp.Engineering.Tests;

public class GeometryValidationTests
{
    [Fact]
    public void ValidWallAndOpening_PassValidation()
    {
        var wall = new WallSegment(
            "W1",
            new PlanPoint(0, 0),
            new PlanPoint(5, 0),
            0.2m,
            3m,
            new[]
            {
                new PlanOpening("D1", OpeningType.Door, 1, 0.9m, 2.1m)
            });

        var plan = new FloorPlan("Ground Floor", new[] { wall });

        Assert.Empty(FloorPlanValidator.Validate(plan));
    }

    [Fact]
    public void ZeroLengthWall_FailsValidation()
    {
        var wall = new WallSegment(
            "W1",
            new PlanPoint(2, 2),
            new PlanPoint(2, 2),
            0.2m,
            3m);

        var plan = new FloorPlan("Ground Floor", new[] { wall });

        Assert.Contains(
            FloorPlanValidator.Validate(plan),
            error => error.Contains("zero length"));
    }

    [Fact]
    public void OpeningBeyondWall_FailsValidation()
    {
        var wall = new WallSegment(
            "W1",
            new PlanPoint(0, 0),
            new PlanPoint(4, 0),
            0.2m,
            3m,
            new[]
            {
                new PlanOpening("D1", OpeningType.Door, 3.5m, 1m, 2m)
            });

        var plan = new FloorPlan("Ground Floor", new[] { wall });

        Assert.Contains(
            FloorPlanValidator.Validate(plan),
            error => error.Contains("extends beyond wall"));
    }

    [Fact]
    public void OpeningAboveWall_FailsValidation()
    {
        var wall = new WallSegment(
            "W1",
            new PlanPoint(0, 0),
            new PlanPoint(5, 0),
            0.2m,
            3m,
            new[]
            {
                new PlanOpening("W1-Window1", OpeningType.Window,
                    1, 1, 1.5m, 2m)
            });

        var plan = new FloorPlan("Ground Floor", new[] { wall });

        Assert.Contains(
            FloorPlanValidator.Validate(plan),
            error => error.Contains("extends above wall"));
    }

    [Fact]
    public void OverlappingOpenings_FailValidation()
    {
        var wall = new WallSegment(
            "W1",
            new PlanPoint(0, 0),
            new PlanPoint(5, 0),
            0.2m,
            3m,
            new[]
            {
                new PlanOpening("D1", OpeningType.Door, 1, 1.5m, 2m),
                new PlanOpening("W1", OpeningType.Window, 2, 1m, 1m, 1m)
            });

        var plan = new FloorPlan("Ground Floor", new[] { wall });

        Assert.Contains(
            FloorPlanValidator.Validate(plan),
            error => error.Contains("overlaps another opening"));
    }

    [Fact]
    public void OpeningsTouchingWithoutOverlap_PassValidation()
    {
        var wall = new WallSegment(
            "W1",
            new PlanPoint(0, 0),
            new PlanPoint(5, 0),
            0.2m,
            3m,
            new[]
            {
                new PlanOpening("D1", OpeningType.Door, 1, 1m, 2m),
                new PlanOpening("D2", OpeningType.Door, 2, 1m, 2m)
            });

        var plan = new FloorPlan("Ground Floor", new[] { wall });

        Assert.Empty(FloorPlanValidator.Validate(plan));
    }

    [Fact]
    public void DuplicateOpeningIdsWithDifferentCapitalisation_FailValidation()
    {
        var wall = new WallSegment(
            "W1",
            new PlanPoint(0, 0),
            new PlanPoint(5, 0),
            0.2m,
            3m,
            new[]
            {
                new PlanOpening("Door1", OpeningType.Door, 1, 1m, 2m),
                new PlanOpening("door1", OpeningType.Door, 3, 1m, 2m)
            });

        var plan = new FloorPlan("Ground Floor", new[] { wall });

        Assert.Contains(
            FloorPlanValidator.Validate(plan),
            error => error.Contains("Duplicate opening ID"));
    }
}
