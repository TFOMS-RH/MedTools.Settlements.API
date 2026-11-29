using MedTools.Settlements.Infrastructure.Database.Common.MedicalRegister.Models.Elements;

namespace MedTools.Settlements.Infrastructure.Common.Models;

internal sealed class CompletedCaseExportRow
{
    public required CompletedCaseDbEntity CompletedCase { get; init; }

    public required PersonDbEntity Person { get; init; }

    public MedicalCaseDbEntity? MedicalCase { get; init; }

    public SanctionDbEntity? Sanction { get; init; }
}
