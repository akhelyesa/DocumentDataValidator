namespace DocumentDataValidator.Models;

public class ValidationError
{
    public string Id { get; set; }
    public string ErrorType { get; set; }
    public string FieldName { get; set; }
    public string Message { get; set; }
}