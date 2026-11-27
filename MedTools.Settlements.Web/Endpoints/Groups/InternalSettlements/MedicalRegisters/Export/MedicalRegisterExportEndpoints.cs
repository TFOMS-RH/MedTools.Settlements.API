using MedTools.Settlements.Web.Endpoints.Handlers.MedicalRegisters.Export;

namespace MedTools.Settlements.Web.Endpoints.Groups.InternalSettlements.MedicalRegisters.Export;

public static class MedicalRegisterExportEndpoints
{
    public static RouteGroupBuilder MapMedicalRegisterExportEndpoints(
        this RouteGroupBuilder builder)
    {
        var group = builder
            .MapGroup("/export")
            .WithTags("Medical Register Export");

        group.MapPost(
            pattern: "/completed-cases",
            handler: ExportCompletedCasesCommand.ExecuteAsync)
            .WithName("ExportCompletedCases")
            .WithDescription("");

        return builder;
    }
}
