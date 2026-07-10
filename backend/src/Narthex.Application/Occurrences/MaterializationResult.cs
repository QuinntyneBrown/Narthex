namespace Narthex.Application.Occurrences;

/// <summary>Counts from one materialization pass over a gathering: rows added and rows removed.</summary>
public sealed record MaterializationResult(int Added, int Removed);
