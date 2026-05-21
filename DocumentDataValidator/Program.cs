using DocumentDataValidator.Services;

var reader = new ExcelReaderService();
var comparison = new ComparisonService();
var report = new ReportService();

var referencePath = Path.Combine("Data", "reference.xlsx");
var receivedPath = Path.Combine("Data", "received.xlsx");

var referenceRecords = reader.Read(referencePath);
var receivedRecords = reader.Read(receivedPath);

Console.WriteLine($"Reference: {referenceRecords.Count} rows");
Console.WriteLine($"Received:  {receivedRecords.Count} rows");

var errors = comparison.Compare(referenceRecords, receivedRecords);
report.PrintToConsole(errors);

Environment.ExitCode = errors.Count == 0 ? 0 : 1;