namespace MalungaApp.Engineering.Projects;

public sealed record ConstructionProject(
    string Id,
    string Name,
    ConstructionProjectType Type,
    string Location,
    string MeasurementUnit = "Metric");
