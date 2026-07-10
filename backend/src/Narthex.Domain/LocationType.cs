namespace Narthex.Domain;

/// <summary>
/// Where a gathering happens. A meeting URL is required for <see cref="Virtual"/> and <see cref="Hybrid"/> (L2-014).
/// </summary>
public enum LocationType
{
    InPerson = 0,
    Virtual = 1,
    Hybrid = 2,
}
