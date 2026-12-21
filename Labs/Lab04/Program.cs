using TravelAgency;

List<IBookable> bookings =
[
    new TravelBooking("BK-1", "Станіслав Троян", "Кемер All-Inclusive", 20200m),
    new TravelBooking("BK-2", "Олена Коваль", "Рим Weekend", 15350m)
];

foreach (var booking in bookings)
{
    booking.Book();
    var tb = (TravelBooking)booking;
    Console.WriteLine($"[Lab04] {tb.Code} | {tb.ClientName} | {tb.TourTitle} ({tb.Price:F2} грн) -> {FormatStatus(tb.IsBooked)}");
}

try
{
    bookings[0].Book();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"[Lab04] Повторне бронювання відхилено: {ex.Message}");
}

bookings[0].CancelBooking();
Console.WriteLine($"[Lab04] {bookings[0].Code} після скасування -> {FormatStatus(bookings[0].IsBooked)}");

static string FormatStatus(bool isBooked) => isBooked ? "заброньовано" : "вільно";

namespace TravelAgency
{
    public interface IBookable
    {
        string Code { get; }
        bool IsBooked { get; }
        void Book();
        void CancelBooking();
    }

    public sealed class TravelBooking(string code, string clientName, string tourTitle, decimal price) : IBookable
    {
        public string Code { get; } = RequireNonEmpty(code, nameof(Code));
        public string ClientName { get; } = RequireNonEmpty(clientName, nameof(ClientName));
        public string TourTitle { get; } = RequireNonEmpty(tourTitle, nameof(TourTitle));
        public decimal Price { get; } = price > 0m ? price : throw new ArgumentOutOfRangeException(nameof(price));
        public bool IsBooked { get; private set; }

        public void Book()
        {
            if (IsBooked)
                throw new InvalidOperationException($"Бронювання {Code} уже активне.");
            IsBooked = true;
        }

        public void CancelBooking() => IsBooked = false;

        private static string RequireNonEmpty(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Поле не може бути порожнім.", name);
            return value.Trim();
        }
    }
}
