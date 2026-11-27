using MedTools.Settlements.Infrastructure.Common.Models;
using MedTools.Settlements.Infrastructure.Database.Common.MedicalRegister.Models.Proxy;

namespace MedTools.Settlements.Infrastructure.Services.Catalogs;

internal static class CompletedCasesExportCatalog
{
    public static IReadOnlyList<ExportColumnDefinition<CompletedCasePersonJoin>> Columns { get; } = [
        new(
            Key: "completed_case.uid",
            Header: "UID законченного случая",
            x => x.CompletedCase.Uid),

        new(
            Key: "patient.last_name",
            Header: "Фамилия пациента",
            x => x.Person.PatientLastName),

        new(
            Key: "patient.first_name",
            Header: "Имя пациента",
            x => x.Person.PatientFirstName),

        new(
            Key: "patient.middle_name",
            Header: "Отчество пациента",
            x => x.Person.PatientMiddleName),

        new(
            Key: "insurance_organization.code",
            Header: "Код СМО",
            x => x.CompletedCase.MedicalRecord.Patient.InsuranceCompanyCode),

        new(
            Key: "medical_organization.code",
            Header: "Код МО",
            x => x.CompletedCase.MedicalOrganizationCode),
        ];
}
