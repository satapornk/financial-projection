namespace FinancialProjection.API.DTOs;

public record TrendSeriesDto(string Name, decimal[] Data);

public record TrendDto(string[] Labels, TrendSeriesDto[] Series);
