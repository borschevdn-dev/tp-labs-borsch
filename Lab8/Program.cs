
using System.Diagnostics;
using System.Text;

const int N = 30_000;

var swTotal = Stopwatch.StartNew();

// 1. Генерация данных
var rnd = new Random(42);
var buyers = new List<string>();
var amounts = new List<int>();

for (int i = 0; i < N; i++)
{
    buyers.Add("user" + rnd.Next(0, 5000));
    amounts.Add(rnd.Next(1, 10_000));
}

// 2. Список уникальных покупателей
var sw = Stopwatch.StartNew();
var unique = new List<string>();
var uniqueSet = new HashSet<string>();

for (int i = 0; i < buyers.Count; i++)
{
    if (uniqueSet.Add(buyers[i]))
        unique.Add(buyers[i]);
}

Console.WriteLine($"Уникальных покупателей: {unique.Count}  ({sw.ElapsedMilliseconds} мс)");

// 3. Текстовый отчёт
sw.Restart();

var reportBuilder = new StringBuilder();

for (int i = 0; i < buyers.Count; i++)
{
    reportBuilder
        .Append(buyers[i])
        .Append(';')
        .Append(amounts[i])
        .AppendLine();
}

string report = reportBuilder.ToString();

Console.WriteLine($"Отчёт: {report.Length} символов  ({sw.ElapsedMilliseconds} мс)");

// 4. Сортировка сумм
sw.Restart();
var sorted = new List<int>(amounts);
sorted.Sort();

Console.WriteLine($"Медианная сумма: {sorted[sorted.Count / 2]}  ({sw.ElapsedMilliseconds} мс)");

// 5. Сумма покупок каждого покупателя
sw.Restart();

var totals = new Dictionary<string, long>();

for (int i = 0; i < buyers.Count; i++)
{
    string buyer = buyers[i];

    if (totals.ContainsKey(buyer))
        totals[buyer] += amounts[i];
    else
        totals[buyer] = amounts[i];
}

string topBuyer = unique[0];
long maxTotal = totals[topBuyer];

foreach (string buyer in unique)
{
    if (totals[buyer] > maxTotal)
    {
        maxTotal = totals[buyer];
        topBuyer = buyer;
    }
}

Console.WriteLine($"Максимум потратил: {topBuyer}  ({sw.ElapsedMilliseconds} мс)");
Console.WriteLine($"ИТОГО: {swTotal.ElapsedMilliseconds} мс");
