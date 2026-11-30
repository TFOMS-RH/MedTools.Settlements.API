using MedTools.Settlements.Core.Enums;
using MedTools.Settlements.Application.Models.Filters.MedicalRegister;
using MedTools.Settlements.Application.Models.Dtos;

namespace MedTools.Settlements.Application.Services.Export;

public interface ICompletedCasesExportService
{
    Task<Stream> ExportAsync(
        IReadOnlyList<string> columns,
        MedicalRegisterAppliedFilters filters,
        MedicalRegisterType registerType,
        CancellationToken cancellationToken);

    public IReadOnlyList<ExportColumnDto> GetAvailableColumns();
}
