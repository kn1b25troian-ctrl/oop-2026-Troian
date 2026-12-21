using TravelAgency;

var summary = new TourSummary("TR-09", "Туреччина", "Сіде", 6, 18500m, "Трансфер включено");
var copy = summary with { Price = 17000m };

Console.WriteLine($"[Lab09] Код={copy.Code[..3]} | Клас={Classifier.Classify(copy)} | {Classifier.TransferText(copy)}");

namespace TravelAgency
{
    public readonly record struct PriceRange(decimal Min, decimal Max);
    public sealed record TourSummary(string Code, string Country, string City, int Days, decimal Price, string? Transfer);

    public static class Classifier
    {
        public static string Classify(TourSummary s) => (s.Price, s.Days) switch
        {
            (< 10000m, <= 4) => "Бюджетний",
            (< 25000m, <= 7) => "Стандарт",
            _ => "Преміум"
        };

        public static string TransferText(TourSummary s)
            => s.Transfer is { Length: > 0 } t ? t : "Без трансферу";
    }
}
