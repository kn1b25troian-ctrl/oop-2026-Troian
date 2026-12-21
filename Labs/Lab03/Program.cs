using TravelAgency;

List<Tour> tours =
[
    new BeachTour("TR-01", "Туреччина", "Кемер", 7, 16000m, true),
    new ExcursionTour("IT-02", "Італія", "Рим", 5, 14000m, 3),
    new AdventureTour("NO-03", "Норвегія", "Тромсе", 6, 22000m, 3500m)
];

foreach (var t in tours)
    Console.WriteLine($"[Lab03] {t.Code} | {t.Country}, {t.City} ({t.Days} дн.) = {t.CalculatePrice():F2} грн");

namespace TravelAgency
{
    public class Tour(string code, string country, string city, int days, decimal basePrice)
    {
        public string Code { get; } = code;
        public string Country { get; } = country;
        public string City { get; } = city;
        public int Days { get; } = days > 0 ? days : throw new ArgumentOutOfRangeException(nameof(days));
        public decimal BasePrice { get; } = basePrice > 0m ? basePrice : throw new ArgumentOutOfRangeException(nameof(basePrice));

        public virtual decimal CalculatePrice() => BasePrice;
    }

    public sealed class BeachTour(string code, string country, string city, int days, decimal basePrice, bool allInclusive)
        : Tour(code, country, city, days, basePrice)
    {
        public bool AllInclusive { get; } = allInclusive;
        public override decimal CalculatePrice() => BasePrice + (AllInclusive ? Days * 600m : 0m);
    }

    public sealed class ExcursionTour(string code, string country, string city, int days, decimal basePrice, int excursions)
        : Tour(code, country, city, days, basePrice)
    {
        public int Excursions { get; } = excursions;
        public override decimal CalculatePrice() => BasePrice + Excursions * 450m;
    }

    public sealed class AdventureTour(string code, string country, string city, int days, decimal basePrice, decimal gearFee)
        : Tour(code, country, city, days, basePrice)
    {
        public decimal GearFee { get; } = gearFee;
        public override decimal CalculatePrice() => BasePrice + GearFee;
    }
}
