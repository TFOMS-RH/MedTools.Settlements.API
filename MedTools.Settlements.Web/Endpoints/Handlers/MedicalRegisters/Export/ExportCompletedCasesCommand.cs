using Microsoft.AspNetCore.Mvc;

using MedTools.Settlements.Application.Services.Export;
using MedTools.Settlements.Web.Common.Models.Request;

namespace MedTools.Settlements.Web.Endpoints.Handlers.MedicalRegisters.Export;

public static class ExportCompletedCasesCommand
{
    public static async Task<IResult> ExecuteAsync(
        [FromBody] ExportCompletedCasesRequest request,
        ICompletedCasesExportService completedCasesExportService,
        CancellationToken cancellationToken)
    {
        var doc = await completedCasesExportService.ExportAsync(
            request.Columns,
            request.AppliedFilters,
            request.RegisterType,
            cancellationToken);

        return Results.File(
            doc,
            contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileDownloadName: $"MedView_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
}
