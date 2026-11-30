using MedTools.Settlements.Application.Services.Export;

namespace MedTools.Settlements.Web.Endpoints.Handlers.MedicalRegisters.Export;

public static class GetAvailableExportColumnsCommand
{
    public static async Task<IResult> ExecuteAsync(
        ICompletedCasesExportService exportService)
    {
        return Results.Ok(
            exportService.GetAvailableColumns());
    }
}
