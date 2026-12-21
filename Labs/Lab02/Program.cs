using TravelAgency;

var tour = new Tour("Туреччина", "Анталья", 18500m);
var client = new Client("Станіслав Троян", "stanislav@example.com");

tour.BookTour();
Console.WriteLine($"1) Заброньовано: {tour.Country}, {tour.City} | статус={FormatAvailability(tour.IsAvailable)} | {client.FullName}");

try
{
    tour.BookTour();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"2) Повторне бронювання відхилено: {ex.Message}");
}

tour.CancelBooking();
Console.WriteLine($"3) Після скасування: статус={FormatAvailability(tour.IsAvailable)}");

try
{
    tour.Price = -500m;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"4) Некоректна ціна відхилена: {ex.Message}");
}

static string FormatAvailability(bool isAvailable) => isAvailable ? "вільний" : "заброньований";

namespace TravelAgency
{
    public sealed class Tour
    {
        private string _country = string.Empty;
        private string _city = string.Empty;
        private decimal _price;

        public Tour(string country, string city, decimal price)
        {
            Country = country;
            City = city;
            Price = price;
            IsAvailable = true;
        }

        public string Country
        {
            get => _country;
            set => _country = RequireNonEmpty(value, nameof(Country));
        }

        public string City
        {
            get => _city;
            set => _city = RequireNonEmpty(value, nameof(City));
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value <= 0m)
                    throw new ArgumentOutOfRangeException(nameof(Price), "Ціна має бути > 0.");
                _price = value;
            }
        }

        public bool IsAvailable { get; private set; }

        public void BookTour()
        {
            if (!IsAvailable)
                throw new InvalidOperationException("Тур уже заброньовано.");
            IsAvailable = false;
        }

        public void CancelBooking() => IsAvailable = true;

        private static string RequireNonEmpty(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Поле не може бути порожнім.", name);
            return value.Trim();
        }
    }

    public sealed class Client
    {
        private string _fullName = string.Empty;
        private string _email = string.Empty;

        public Client(string fullName, string email)
        {
            FullName = fullName;
            Email = email;
        }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ім'я не може бути порожнім.", nameof(FullName));
                _fullName = value.Trim();
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                    throw new ArgumentException("Некоректний email.", nameof(Email));
                _email = value.Trim();
            }
        }
    }
}
