namespace MalungaApp.Engineering.Calculations.Concrete;

public sealed record ConcreteMixRatio(
    decimal CementParts,
    decimal SandParts,
    decimal AggregateParts)
{
    public decimal TotalParts =>
        CementParts + SandParts + AggregateParts;

    public bool IsValid =>
        CementParts > 0 &&
        SandParts > 0 &&
        AggregateParts > 0;
}

public sealed record ConcreteCalculationInput(
    decimal LengthMetres,
    decimal WidthMetres,
    decimal DepthMetres,
    ConcreteMixRatio? MixRatio = null,
    decimal? DryVolumeFactor = null);

public sealed record ConcreteCalculationResult(
    decimal WetVolumeCubicMetres,
    decimal? DryVolumeCubicMetres,
    decimal? CementVolumeCubicMetres,
    decimal? SandVolumeCubicMetres,
    decimal? AggregateVolumeCubicMetres,
    string CalculationStatus);

public static class ConcreteCalculation
{
    public static ConcreteCalculationResult Calculate(
        ConcreteCalculationInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (input.LengthMetres <= 0 ||
            input.WidthMetres <= 0 ||
            input.DepthMetres <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(input),
                "All dimensions must be greater than zero.");
        }

        decimal wetVolume =
            input.LengthMetres *
            input.WidthMetres *
            input.DepthMetres;

        if (input.MixRatio is null)
        {
            if (input.DryVolumeFactor is not null)
                throw new ArgumentException(
                    "A dry volume factor requires a mix ratio.");

            return new ConcreteCalculationResult(
                wetVolume,
                null, null, null, null,
                "Volume calculated. No mix ratio selected.");
        }

        if (!input.MixRatio.IsValid)
        {
            throw new ArgumentException(
                "All mix ratio parts must be greater than zero.");
        }

        if (input.DryVolumeFactor is null ||
            input.DryVolumeFactor <= 0)
        {
            throw new ArgumentException(
                "Supply a valid dry volume factor for material quantities.");
        }

        decimal dryVolume =
            wetVolume * input.DryVolumeFactor.Value;

        decimal totalParts = input.MixRatio.TotalParts;

        decimal cement = dryVolume *
            input.MixRatio.CementParts / totalParts;

        decimal sand = dryVolume *
            input.MixRatio.SandParts / totalParts;

        decimal aggregate = dryVolume *
            input.MixRatio.AggregateParts / totalParts;

        return new ConcreteCalculationResult(
            wetVolume,
            dryVolume,
            cement,
            sand,
            aggregate,
            "Material volumes calculated using the supplied mix ratio and dry volume factor.");
    }
}
