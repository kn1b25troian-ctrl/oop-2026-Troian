using TravelAgency;

var a = new Tour("TR-1", "Туреччина", "Кемер", 7, 16000m);
var b = new Tour("GR-2", "Греція", "Афіни", 5, 19500m);

var best = TourOps.ChooseBy(a, b, t => t.Price);
var ok = OperationResult<Tour>.Success(best, "Обрано дорожчий варіант");
var fail = OperationResult<Tour>.Failure("Не знайдено турів за фільтром");

Console.WriteLine($"[Lab05] {ok.Message}: {TourOps.DescribeTour(ok.Value!)}");
Console.WriteLine($"[Lab05] Статус: не знайдено — {fail.Message}");

namespace TravelAgency
{
    public class Tour(string code, string country, string city, int days, decimal price)
    {
        public string Code { get; } = RequireNonEmpty(code, nameof(Code));
        public string Country { get; } = RequireNonEmpty(country, nameof(Country));
        public string City { get; } = RequireNonEmpty(city, nameof(City));
        public int Days { get; } = days > 0 ? days : throw new ArgumentOutOfRangeException(nameof(days));
        public decimal Price { get; } = price > 0m ? price : throw new ArgumentOutOfRangeException(nameof(price));

        private static string RequireNonEmpty(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Поле не може бути порожнім.", name);
            return value.Trim();
        }
    }

    public sealed class OperationResult<T>
    {
        private OperationResult(bool isSuccess, T? value, string message)
            => (IsSuccess, Value, Message) = (isSuccess, value, message);

        public bool IsSuccess { get; }
        public T? Value { get; }
        public string Message { get; }

        public static OperationResult<T> Success(T value, string message = "OK") => new(true, value, message);
        public static OperationResult<T> Failure(string message) => new(false, default, message);
    }

    public static class TourOps
    {
        public static T ChooseBy<T, TKey>(T first, T second, Func<T, TKey> key) where TKey : IComparable<TKey>
            => key(first).CompareTo(key(second)) >= 0 ? first : second;

        public static string DescribeTour<T>(T tour) where T : Tour
            => $"{tour.Code} ({tour.Country}, {tour.City}, {tour.Days} дн., {tour.Price:F2} грн)";
    }
}
