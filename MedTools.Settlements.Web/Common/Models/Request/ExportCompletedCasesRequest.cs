using MedTools.Settlements.Application.Models.Filters.MedicalRegister;
using MedTools.Settlements.Core.Enums;

namespace MedTools.Settlements.Web.Common.Models.Request;
public sealed record ExportCompletedCasesRequest(
    MedicalRegisterType RegisterType,
    MedicalRegisterAppliedFilters AppliedFilters,
    IReadOnlyList<string> Columns);
