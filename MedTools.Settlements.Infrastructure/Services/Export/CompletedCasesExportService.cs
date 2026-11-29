using Microsoft.EntityFrameworkCore;

using MedTools.Settlements.Core.Enums;

using MedTools.Settlements.Application.Models.Filters.MedicalRegister;
using MedTools.Settlements.Application.Services.Export;

using MedTools.Settlements.Infrastructure.Services.Helpers;
using MedTools.Settlements.Infrastructure.Services.Writers;
using MedTools.Settlements.Infrastructure.Services.Builders;
using MedTools.Settlements.Infrastructure.Services.Catalogs;

namespace MedTools.Settlements.Infrastructure.Services.Export;

public sealed class CompletedCasesExportService(
    MedicalRegisterDbContextResolver dbContextResolver,
    MedicalRegisterFilterResolver filterResolver) : ICompletedCasesExportService
{
    public async Task<Stream> ExportAsync(
        IReadOnlyList<string> columns,
        MedicalRegisterAppliedFilters filters,
        MedicalRegisterType registerType,
        CancellationToken cancellationToken)
    {
        var dbContext = dbContextResolver.GetDbContext(registerType);

        var resolvedFilterKeys = await filterResolver.ResolveAsync(
            filters,
            cancellationToken);

        var filteredQuery = FilteredMedicalRegisterQueryBuilder.Build(
            filters,
            resolvedFilterKeys,
            dbContext);

        var exportColumns = columns
            .Select(key => CompletedCasesExportCatalog.Columns.First(x => x.Key == key))
            .ToList();

        var requiredSources = exportColumns
            .Select(x => x.Source)
            .ToHashSet();

        var exportQuery = CompletedCasesExportQueryBuilder.Build(
            filteredQuery,
            requiredSources);

        var projection = CompletedCasesExportProjectionBuilder.Build(
            exportColumns);

        var resultQuery = exportQuery.Select(projection);

        var headers = exportColumns
            .Select(x => x.Header)
            .ToArray();

        return await ExcelExportWriter.WriteAsync(
            headers,
            resultQuery.AsAsyncEnumerable(),
            cancellationToken);
    }
}
