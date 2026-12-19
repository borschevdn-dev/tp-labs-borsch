namespace TrigCalculator.Core;

public class MemoryCalculationLogger : ICalculationLogger
{
    public List<string> Messages { get; } = new();

    public void Log(string message)
    {
        Messages.Add(message);
    }
}