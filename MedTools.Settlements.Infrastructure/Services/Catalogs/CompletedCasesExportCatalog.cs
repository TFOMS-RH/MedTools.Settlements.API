using MedTools.Settlements.Infrastructure.Common.Enums;
using MedTools.Settlements.Infrastructure.Common.Models;

namespace MedTools.Settlements.Infrastructure.Services.Catalogs;

internal static class CompletedCasesExportCatalog
{
    public static IReadOnlyList<ExportColumnDefinition<CompletedCaseExportRow>> Columns { get; } = [
        new(
            Key: "completed_case.uid",
            Header: "UID законченного случая",
            Source: ExportSource.CompletedCase,
            x => x.CompletedCase.Uid),

        new(
            Key: "patient.last_name",
            Header: "Фамилия пациента",
            Source: ExportSource.Person,
            x => x.Person.PatientLastName),

        new(
            Key: "patient.first_name",
            Header: "Имя пациента",
            Source: ExportSource.Person,
            x => x.Person.PatientFirstName),

        new(
            Key: "patient.middle_name",
            Header: "Отчество пациента",
            Source: ExportSource.Person,
            x => x.Person.PatientMiddleName),

        new(
            Key: "insurance_organization.code",
            Header: "Код СМО",
            Source: ExportSource.Patient,
            x => x.CompletedCase.MedicalRecord.Patient.InsuranceCompanyCode),

        new(
            Key: "medical_organization.code",
            Header: "Код МО",
            Source: ExportSource.CompletedCase,
            x => x.CompletedCase.MedicalOrganizationCode),

        new(
            "medical_case.uid",
            "UID медицинского случая",
            ExportSource.MedicalCase,
            x => x.MedicalCase == null
                ? (int?)null
                : x.MedicalCase.Uid)
        ];
}
