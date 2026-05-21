using ClosedXML.Excel;
using DocumentDataValidator.Models;

namespace DocumentDataValidator.Services;

public class ExcelReaderService
{
    public List<DocumentRecord> Read(string filePath)
    {
        var records = new List<DocumentRecord>();

        using var workbook = new XLWorkbook(filePath);
        var worksheet = workbook.Worksheet(1);

        var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

        foreach ( var row in rows)
        {
            records.Add(new DocumentRecord
            {
                Id = row.Cell(1).GetString(),
                Name = row.Cell(2).GetString(),
                Status = row.Cell(3).GetString(),
                Value = row.Cell(4).GetString()
            });
        }
        return records;
    }
}
