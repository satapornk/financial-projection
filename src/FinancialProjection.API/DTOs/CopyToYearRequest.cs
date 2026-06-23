namespace FinancialProjection.API.DTOs;

/// <param name="FromYear">Source year to copy line items from.</param>
/// <param name="ToYear">Destination year.</param>
/// <param name="Mode">
///   Null on first call (returns conflicts if any).
///   "replace" → delete all existing toYear items then copy.
///   "merge"   → copy only items that don't exist in toYear (by name + subCategory).
/// </param>
public record CopyToYearRequest(int FromYear, int ToYear, string? Mode = null);
