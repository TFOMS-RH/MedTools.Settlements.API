using MedTools.Settlements.Infrastructure.Common.Enums;
using MedTools.Settlements.Infrastructure.Common.Models;
using MedTools.Settlements.Infrastructure.Database.Common.MedicalRegister.Models.Proxy;

namespace MedTools.Settlements.Infrastructure.Services.Builders;

internal static class CompletedCasesExportQueryBuilder
{
    public static IQueryable<CompletedCaseExportRow> Build(
        IQueryable<CompletedCasePersonJoin> filteredQuery,
        IReadOnlySet<ExportSource> requiredSources)
    {
        var query = filteredQuery.Select(
            x => new CompletedCaseExportRow
            {
                CompletedCase = x.CompletedCase,
                Person = x.Person
            });

        if (requiredSources.Contains(ExportSource.MedicalCase) ||
            requiredSources.Contains(ExportSource.Sanction))
        {
            query = ExpandMedicalCases(query);
        }

        if (requiredSources.Contains(ExportSource.Sanction))
        {
            query = ExpandSanctions(query);
        }

        return query;
    }

    private static IQueryable<CompletedCaseExportRow> ExpandMedicalCases(
        IQueryable<CompletedCaseExportRow> query)
    {
        return query.SelectMany(
            x => x.CompletedCase.MedicalCases.DefaultIfEmpty(),
            (x, medicalCase) => new CompletedCaseExportRow
            {
                CompletedCase = x.CompletedCase,
                Person = x.Person,
                MedicalCase = medicalCase
            });
    }

    private static IQueryable<CompletedCaseExportRow> ExpandSanctions(
        IQueryable<CompletedCaseExportRow> query)
    {
        return query.SelectMany(
            x => x.MedicalCase!.Sanctions.DefaultIfEmpty(),
            (x, sanction) => new CompletedCaseExportRow
            {
                CompletedCase = x.CompletedCase,
                Person = x.Person,
                MedicalCase = x.MedicalCase,
                Sanction = sanction
            });
    }
}