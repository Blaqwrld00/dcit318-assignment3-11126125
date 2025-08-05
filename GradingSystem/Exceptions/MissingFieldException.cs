namespace GradingSystem.Exceptions;

public class MissingDataFieldException : Exception
{
    public MissingDataFieldException(string message) : base(message)
    {
    }
}