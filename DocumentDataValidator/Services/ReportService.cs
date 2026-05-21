using DocumentDataValidator.Models;

namespace DocumentDataValidator.Services;

public class ReportService
{
    public void PrintToConsole(List<ValidationError> errors)
    {
        Console.WriteLine();
        Console.WriteLine("=== Document Data Validator Report ===");

        if (errors.Count == 0)
        {
            Console.WriteLine("No errors found.");
            Console.WriteLine("Result: SUCCESS");
            return;
        }

        Console.WriteLine($"Total errors: {errors.Count}");
        Console.WriteLine();

        foreach (var group in errors.GroupBy(e => e.ErrorType))
        {
            Console.WriteLine($"--- {group.Key} ({group.Count()}) ---");

            foreach (var e in group)
            {
                Console.WriteLine(
                    $"[{e.ErrorType}] ID={e.Id} Field={e.FieldName} — {e.Message}");
            }

            Console.WriteLine();
        }

        Console.WriteLine("Result: FAILED");
    }
}