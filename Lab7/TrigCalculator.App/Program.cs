using TrigCalculator.App;
using ConsoleTables;
using TrigCalculator.Core;

Console.OutputEncoding = System.Text.Encoding.UTF8;

ICalculationLogger logger = new ConsoleCalculationLogger();
var calculator = new TrigonometryCalculator(logger);

while (true)
{
    Console.WriteLine("\n=== ТРИГОНОМЕТРИЧЕСКИЙ КАЛЬКУЛЯТОР ===");

    var table = new ConsoleTable("Номер", "Операция");
    table.AddRow("1", "sin(x)");
    table.AddRow("2", "cos(x)");
    table.AddRow("3", "tg(x)");
    table.AddRow("4", "ctg(x)");
    table.AddRow("0", "Выход");
    table.Write(Format.Alternative);

    Console.Write("Выберите операцию: ");
    string? choice = Console.ReadLine();

    if (choice == "0")
        break;

    if (choice is not ("1" or "2" or "3" or "4"))
    {
        Console.WriteLine("Неизвестная операция.");
        continue;
    }

    try
    {
        Console.Write("Введите угол: ");
        double angle = ReadDouble();

        Console.Write("Введите точность (например, 0.000001): ");
        double precision = ReadDouble();

        Console.WriteLine("Единица измерения:");
        Console.WriteLine("1. Радианы");
        Console.WriteLine("2. Градусы");
        Console.Write("Ваш выбор: ");

        AngleUnit unit = Console.ReadLine() switch
        {
            "1" => AngleUnit.Radians,
            "2" => AngleUnit.Degrees,
            _ => throw new ArgumentException("Неверная единица измерения.")
        };

        double result = choice switch
        {
            "1" => calculator.CalculateSin(angle, precision, unit),
            "2" => calculator.CalculateCos(angle, precision, unit),
            "3" => calculator.CalculateTan(angle, precision, unit),
            "4" => calculator.CalculateCot(angle, precision, unit),
            _ => throw new ArgumentException("Неизвестная операция.")
        };

        Console.WriteLine($"Результат: {result:F10}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}

static double ReadDouble()
{
    string? input = Console.ReadLine()?.Replace(',', '.');

    if (!double.TryParse(
        input,
        System.Globalization.NumberStyles.Float,
        System.Globalization.CultureInfo.InvariantCulture,
        out double value))
    {
        throw new ArgumentException("Введите корректное число.");
    }

    return value;
}

Console.WriteLine("Работа калькулятора завершена.");
