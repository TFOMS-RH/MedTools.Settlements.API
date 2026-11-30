using ClosedXML.Excel;

namespace MedTools.Settlements.Infrastructure.Services.Writers;

internal static class ExcelExportWriter
{
    private const int MaxRows = 1_048_576;
    private const int MaxColumns = 16_384;

    public static async Task<Stream> WriteAsync(
        IReadOnlyList<string> headers,
        IAsyncEnumerable<object?[]> rows,
        CancellationToken cancellationToken)
    {
        if (headers.Count is 0 or > MaxColumns)
        {
            throw new ArgumentOutOfRangeException(nameof(headers));
        }

        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Реестр");

        for (var i = 0; i < headers.Count; i++)
        {
            worksheet.Cell(1, i + 1).Value = headers[i];
        }

        var rowIndex = 2;

        await foreach (var row in rows
            .WithCancellation(cancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (rowIndex > MaxRows)
            {
                throw new InvalidOperationException(
                    "Превышено допустимое количество строк Excel.");
            }

            if (row.Length != headers.Count)
            {
                throw new InvalidOperationException(
                    "Количество значений не соответствует количеству колонок.");
            }

            for (var columnIndex = 0;
                 columnIndex < row.Length;
                 columnIndex++)
            {
                worksheet.Cell(rowIndex, columnIndex + 1).Value =
                    XLCellValue.FromObject(row[columnIndex]);
            }

            rowIndex++;
        }

        worksheet.Range(1, 1, 1, headers.Count)
            .Style.Font.Bold = true;

        worksheet.SheetView.FreezeRows(1);

        cancellationToken.ThrowIfCancellationRequested();

        var stream = new MemoryStream();

        try
        {
            workbook.SaveAs(stream);

            stream.Position = 0;

            return stream;
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }
}