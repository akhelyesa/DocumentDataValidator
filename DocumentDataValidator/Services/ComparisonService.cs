using DocumentDataValidator.Models;

namespace DocumentDataValidator.Services;

public class ComparisonService
{
    public List<ValidationError> Compare(
        List<DocumentRecord> reference,
        List<DocumentRecord> received)
    {
        var errors = new List<ValidationError>();

        var referenceById = reference.ToDictionary(r => r.Id, r => r);
        var receivedIds = received.Select(r => r.Id).ToHashSet();

        foreach (var rec in received)
        {
            CheckEmpty(errors, rec, nameof(rec.Id), rec.Id);
            CheckEmpty(errors, rec, nameof(rec.Name), rec.Name);
            CheckEmpty(errors, rec, nameof(rec.Status), rec.Status);
            CheckEmpty(errors, rec, nameof(rec.Value), rec.Value);

            if (!referenceById.ContainsKey(rec.Id))
            {
                errors.Add(new ValidationError
                {
                    ErrorType = "UnknownId",
                    Id = rec.Id,
                    FieldName = "-",
                    Message = "Id not found in reference dataset"
                });
                continue;
            }

            var referenceRecord = referenceById[rec.Id];
            CompareField(errors, rec.Id, "Name", referenceRecord.Name, rec.Name);
            CompareField(errors, rec.Id, "Status", referenceRecord.Status, rec.Status);
            CompareField(errors, rec.Id, "Value", referenceRecord.Value, rec.Value);
        }

        foreach (var refRec in reference)
        {
            if (!receivedIds.Contains(refRec.Id))
            {
                errors.Add(new ValidationError
                {
                    ErrorType = "MissingRow",
                    Id = refRec.Id,
                    FieldName = "-",
                    Message = "Document exists in reference but not in received"
                });
            }
        }

        return errors;
    }

    private static void CheckEmpty(
        List<ValidationError> errors,
        DocumentRecord rec,
        string fieldName,
        string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add(new ValidationError
            {
                ErrorType = "EmptyField",
                Id = rec.Id,
                FieldName = fieldName,
                Message = $"{fieldName} is empty"
            });
        }
    }

    private static void CompareField(
        List<ValidationError> errors,
        string recordId,
        string fieldName,
        string expected,
        string actual)
    {
        if (!string.Equals(expected, actual, StringComparison.OrdinalIgnoreCase))
        {
            errors.Add(new ValidationError
            {
                ErrorType = "Mismatch",
                Id = recordId,
                FieldName = fieldName,
                Message = $"Expected '{expected}', got '{actual}'"
            });
        }
    }
}