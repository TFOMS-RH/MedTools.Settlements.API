namespace MedTools.Settlements.Application.Models.Dtos;

public sealed record ExportColumnDto(
    string Key,
    string Header,
    string Group);