namespace OrderEditor.Core.Exceptions;

public class SimulatedSaveException : Exception
{
    public SimulatedSaveException(string message)
        : base(message)
    {
    }
}