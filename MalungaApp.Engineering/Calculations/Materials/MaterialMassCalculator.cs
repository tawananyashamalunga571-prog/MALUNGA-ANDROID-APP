namespace MalungaApp.Engineering.Calculations.Materials;

public sealed record MaterialMassInput(
    decimal RequiredMassKg,
    decimal PackageMassKg);

public sealed record MaterialMassResult(
    decimal RequiredMassKg,
    decimal PackageMassKg,
    decimal ExactPackageCount,
    decimal WholePackagesToPurchase,
    decimal UnusedMassKg);

public static class MaterialMassCalculator
{
    public static MaterialMassResult Calculate(MaterialMassInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (input.RequiredMassKg <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(input.RequiredMassKg),
                "Required mass must be greater than zero.");

        if (input.PackageMassKg <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(input.PackageMassKg),
                "Package mass must be greater than zero.");

        decimal exactPackages =
            input.RequiredMassKg / input.PackageMassKg;

        decimal wholePackages =
            decimal.Ceiling(exactPackages);

        decimal unusedMass =
            (wholePackages * input.PackageMassKg)
            - input.RequiredMassKg;

        return new MaterialMassResult(
            input.RequiredMassKg,
            input.PackageMassKg,
            exactPackages,
            wholePackages,
            unusedMass);
    }
}
