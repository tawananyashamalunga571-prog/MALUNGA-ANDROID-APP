using MalungaApp.Engineering.Calculations.Concrete;
using MalungaApp.Engineering.Calculations.Materials;
using Xunit;

namespace MalungaApp.Engineering.Tests;

public class EngineeringCalculationTests
{
    [Theory]
    [InlineData(100, 25, 4, 4)]
    [InlineData(100, 50, 2, 2)]
    [InlineData(101, 50, 2.02, 3)]
    [InlineData(60, 32.5, 1.8461538461538462, 2)]
    public void MaterialPackages_AreCalculatedCorrectly(
        decimal required,
        decimal package,
        decimal exact,
        decimal whole)
    {
        var result = MaterialMassCalculator.Calculate(
            new MaterialMassInput(required, package));

        Assert.True(Math.Abs(exact - result.ExactPackageCount) < 0.000000000001m);
        Assert.Equal(whole, result.WholePackagesToPurchase);
    }

    [Fact]
    public void ConcreteVolume_IsCalculatedWithoutMixRatio()
    {
        var result = ConcreteCalculation.Calculate(
            new ConcreteCalculationInput(2, 3, 0.1m));

        Assert.Equal(0.6m, result.WetVolumeCubicMetres);
        Assert.Null(result.CementVolumeCubicMetres);
    }

    [Fact]
    public void ConcreteMaterials_UseSuppliedMixRatio()
    {
        var result = ConcreteCalculation.Calculate(
            new ConcreteCalculationInput(
                2, 3, 0.1m,
                new ConcreteMixRatio(1, 2, 4),
                1.5m));

        Assert.Equal(0.9m, result.DryVolumeCubicMetres);
        Assert.Equal(
            0.9m,
            result.CementVolumeCubicMetres +
            result.SandVolumeCubicMetres +
            result.AggregateVolumeCubicMetres);
    }

    [Fact]
    public void InvalidMaterialMass_IsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            MaterialMassCalculator.Calculate(
                new MaterialMassInput(100, 0)));
    }

    [Fact]
    public void InvalidConcreteDimensions_AreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ConcreteCalculation.Calculate(
                new ConcreteCalculationInput(0, 3, 0.1m)));
    }
}
