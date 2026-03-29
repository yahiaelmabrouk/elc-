// Activity 1: Setup
List<Transaction> GetFakeData()
{
    return new List<Transaction>
    {
        new(1, "Hardware", 1200.50, new DateTime(2023, 1, 15), "France"),
        new(2, "Software", 300.00, new DateTime(2023, 1, 16), "USA"),
        new(3, "Service",  150.00, new DateTime(2023, 1, 17), "France"),
        new(4, "Hardware", 899.99, new DateTime(2023, 1, 20), "Germany"),
        new(5, "Software",  50.00, new DateTime(2023, 1, 20), "France")
    };
}

var data = GetFakeData();

// Activity 2: Filtering and Sorting (Where, OrderBy)
var frenchTransactions = data
    .Where(t => t.Country == "France")       // Filter
    .OrderByDescending(t => t.Amount);       // Sort

Console.WriteLine("--- France Transactions ---");
foreach (var t in frenchTransactions)
{
    Console.WriteLine(t);
}

// Activity 3: Projection (Select)
var report = data.Select(t => new {
    Name = t.Category,
    Info = $"Amount: {t.Amount}€"
});

Console.WriteLine("\n--- Simplified Report ---");
foreach (var line in report)
{
    Console.WriteLine($"{line.Name} -> {line.Info}");
}

// Activity 4: Aggregation (Sum, Average, Max)
double total   = data.Sum(t => t.Amount);
double average = data.Average(t => t.Amount);

Console.WriteLine("\n--- Stats ---");
Console.WriteLine($"Total Sales: {total}€");
Console.WriteLine($"Average: {average:F2}€");

// Activity 5: Grouping (GroupBy)
var statsByCountry = data
    .GroupBy(t => t.Country)               // The key will be the Country
    .Select(g => new {
        Country = g.Key,
        Total   = g.Sum(t => t.Amount),
        Count   = g.Count()
    });

Console.WriteLine("\n--- By Country ---");
foreach (var stat in statsByCountry)
{
    Console.WriteLine($"Country: {stat.Country}, Total: {stat.Total} ({stat.Count} sales)");
}

// Application Exercise: The Data Pipeline
string rawCsv = "Laptop, 900; Mouse, 25; Keyboard, 45; Screen, 150; USBKey, 10; Webcam, 3000; Cable, 5";
// Note: "Webcam, 3000" is a data entry error (outlier)

var top3 = rawCsv
    .Split(';')                                          // 1. Split
    .Select(entry => {
        var parts = entry.Split(',');
        return new { Name = parts[0].Trim(), Price = double.Parse(parts[1].Trim()) };
    })                                                   // 2. Clean
    .Where(p => p.Price <= 1000)                         // 3. Filter outliers
    .OrderBy(p => p.Price)                               // 4. Sort ascending
    .Take(3);                                            // 5. Take first 3

Console.WriteLine("\n--- Top 3 Cheapest Products ---");
foreach (var product in top3)                            // 6. Display
{
    Console.WriteLine($"{product.Name}: {product.Price}€");
}

// Record definition
public record Transaction(int Id, string Category, double Amount, DateTime Date, string Country);
