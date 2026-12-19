
namespace TrigCalculator.Core;

public enum AngleUnit
{
    Radians,
    Degrees
}

public class TrigonometryCalculator
{
    private readonly ICalculationLogger _logger;

    public TrigonometryCalculator(ICalculationLogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public double CalculateSin(double angle, double precision, AngleUnit unit)
    {
        ValidatePrecision(precision);

        double x = Normalize(ToRadians(angle, unit));
        double result = SinTaylor(x, precision);

        _logger.Log($"sin({angle}) = {result}");
        return result;
    }

    public double CalculateCos(double angle, double precision, AngleUnit unit)
    {
        ValidatePrecision(precision);

        double x = Normalize(ToRadians(angle, unit));
        double result = CosTaylor(x, precision);

        _logger.Log($"cos({angle}) = {result}");
        return result;
    }

    public double CalculateTan(double angle, double precision, AngleUnit unit)
    {
        ValidatePrecision(precision);

        double x = Normalize(ToRadians(angle, unit));
        double sin = SinTaylor(x, precision / 10);
        double cos = CosTaylor(x, precision / 10);

        if (Math.Abs(cos) < precision)
            throw new ArgumentException("Тангенс не определён для данного угла.");

        double result = sin / cos;

        _logger.Log($"tg({angle}) = {result}");
        return result;
    }

    public double CalculateCot(double angle, double precision, AngleUnit unit)
    {
        ValidatePrecision(precision);

        double x = Normalize(ToRadians(angle, unit));
        double sin = SinTaylor(x, precision / 10);
        double cos = CosTaylor(x, precision / 10);

        if (Math.Abs(sin) < precision)
            throw new ArgumentException("Котангенс не определён для данного угла.");

        double result = cos / sin;

        _logger.Log($"ctg({angle}) = {result}");
        return result;
    }

    private static double SinTaylor(double x, double precision)
    {
        double sum = 0;
        double term = x;

        for (int n = 0; n < 100000; n++)
        {
            sum += term;

            double next = -term * x * x /
                          ((2.0 * n + 2) * (2.0 * n + 3));

            if (Math.Abs(next) <= precision)
                return sum;

            term = next;
        }

        throw new ArithmeticException("Не удалось достичь заданной точности.");
    }

    private static double CosTaylor(double x, double precision)
    {
        double sum = 0;
        double term = 1;

        for (int n = 0; n < 100000; n++)
        {
            sum += term;

            double next = -term * x * x /
                          ((2.0 * n + 1) * (2.0 * n + 2));

            if (Math.Abs(next) <= precision)
                return sum;

            term = next;
        }

        throw new ArithmeticException("Не удалось достичь заданной точности.");
    }

    private static double ToRadians(double angle, AngleUnit unit)
    {
        if (!double.IsFinite(angle))
            throw new ArgumentException("Угол должен быть конечным числом.");

        return unit == AngleUnit.Degrees
            ? angle * Math.PI / 180.0
            : angle;
    }

    private static double Normalize(double x)
    {
        return Math.IEEERemainder(x, 2 * Math.PI);
    }

    private static void ValidatePrecision(double precision)
    {
        if (!double.IsFinite(precision) || precision <= 0 || precision >= 1)
            throw new ArgumentOutOfRangeException(
                nameof(precision),
                "Точность должна быть больше 0 и меньше 1.");
    }
}
