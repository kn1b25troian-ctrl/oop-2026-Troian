using TravelAgency;

List<Tour> tours =
[
    new("TR-1", "Туреччина", "Кемер", 7, 16000m),
    new("EG-2", "Єгипет", "Шарм", 6, 15000m),
    new("GR-3", "Греція", "Крит", 8, 29000m)
];

var selected = tours
    .Where(t => t.Days >= 5 && t.Price <= 25000m)
    .OrderBy(t => t.Country)
    .ThenBy(t => t.Price)
    .Select(t => new { t.Country, t.City, t.Price })
    .ToList();

Console.WriteLine($"[Lab07] Відібрано пропозицій: {selected.Count}");

var groups = tours
    .GroupBy(t => t.Country)
    .Select(g => new { Country = g.Key, Count = g.Count(), Avg = g.Average(x => x.Price) });

foreach (var g in groups)
    Console.WriteLine($"[Lab07] {g.Country}: {g.Count} шт., середня ціна {g.Avg:F2} грн");

namespace TravelAgency
{
    public sealed record Tour(string Code, string Country, string City, int Days, decimal Price);
}
