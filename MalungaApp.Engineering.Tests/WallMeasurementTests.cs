using MalungaApp.Engineering.Geometry;
using Xunit;

namespace MalungaApp.Engineering.Tests;

public class WallMeasurementTests
{
    [Fact]
    public void WallArea_SubtractsDoorOpening()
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

        var result = WallMeasurementCalculator.Calculate(
            new FloorPlan("Test", new[] { wall }));

        Assert.Equal(5m, result.TotalWallLengthMetres);
        Assert.Equal(15m, result.TotalGrossAreaSquareMetres);
        Assert.Equal(1.89m, result.TotalOpeningAreaSquareMetres);
        Assert.Equal(13.11m, result.TotalNetAreaSquareMetres);
    }

    [Fact]
    public void DiagonalWall_CalculatesCorrectLength()
    {
        var wall = new WallSegment(
            "W1",
            new PlanPoint(0, 0),
            new PlanPoint(3, 4),
            0.2m,
            3m);

        var result = WallMeasurementCalculator.Calculate(
            new FloorPlan("Diagonal test", new[] { wall }));

        Assert.Equal(5m, result.TotalWallLengthMetres);
    }

    [Fact]
    public void InvalidFloorPlan_IsRejected()
    {
        var wall = new WallSegment(
            "W1",
            new PlanPoint(0, 0),
            new PlanPoint(0, 0),
            0.2m,
            3m);

        Assert.Throws<ArgumentException>(() =>
            WallMeasurementCalculator.Calculate(
                new FloorPlan("Invalid", new[] { wall })));
    }
}
