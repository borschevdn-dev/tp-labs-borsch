using TrigCalculator.Core;

namespace TrigCalculator.App;

public class ConsoleCalculationLogger : ICalculationLogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[LOG] {message}");
    }
}