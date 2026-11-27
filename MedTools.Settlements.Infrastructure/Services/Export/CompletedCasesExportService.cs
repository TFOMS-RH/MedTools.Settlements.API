using MedTools.Settlements.Core.Enums;

using MedTools.Settlements.Application.Services.Export;
using MedTools.Settlements.Application.Models.Filters.MedicalRegister;

using MedTools.Settlements.Infrastructure.Services.Builders;
using MedTools.Settlements.Infrastructure.Services.Catalogs;

namespace MedTools.Settlements.Infrastructure.Services.Export;

public sealed class CompletedCasesExportService : ICompletedCasesExportService
{
    public Task<Stream> ExportAsync(
        IReadOnlyList<string> columns,
        MedicalRegisterAppliedFilters filters,
        MedicalRegisterType registerType,
        CancellationToken cancellationToken)
    {
        var exportColumns = columns
            .Select(key => CompletedCasesExportCatalog.Columns.First(x => x.Key == key))
            .ToList();

        var projection = CompletedCasesExportProjectionBuilder.Build(
            exportColumns);

        var strings = projection.ToString();

        return Task.FromResult(Stream.Null);
    }
}
