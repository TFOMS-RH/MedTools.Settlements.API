namespace MedTools.Settlements.Application.Models.Filters.MedicalRegister.Groups;

public sealed record InternalServiceFilters(
    List<int> CompletedCaseUids,
    List<int> MedicalCaseUids,
    List<int> PatientUids,
    List<int> InvoiceUids,
    string InvoiceNumber,
    string InvoiceBillingMonth,
    string InvoiceBillingYear);