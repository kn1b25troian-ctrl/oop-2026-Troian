using TravelAgency;

var service = new BookingService();
var seats = 2;
var date = DateOnly.FromDateTime(DateTime.Today.AddDays(10));

service.TryBook("TR-10", ref seats, 15000m, date, 1);
service.TryBook("TR-10", ref seats, 15000m, date, 5);
service.TryBook("TR-10", ref seats, -50m, date, 1);

namespace TravelAgency
{
    public sealed class NoAvailableSeatsException(string code) : Exception($"Немає місць для туру {code}.");

    public sealed class BookingService
    {
        public void TryBook(string code, ref int seatsLeft, decimal price, DateOnly departure, int count)
        {
            try
            {
                if (count <= 0) throw new ArgumentOutOfRangeException(nameof(count));
                if (price <= 0m) throw new ArgumentOutOfRangeException(nameof(price));
                if (departure < DateOnly.FromDateTime(DateTime.Today)) throw new ArgumentException("Дата в минулому.", nameof(departure));
                if (seatsLeft < count) throw new NoAvailableSeatsException(code);

                seatsLeft -= count;
                Console.WriteLine($"[Lab10] Заброньовано, вільних місць: {seatsLeft}");
            }
            catch (NoAvailableSeatsException ex)
            {
                Console.WriteLine($"[Lab10] Місця вичерпано ({ex.Message}), вільних місць: {seatsLeft}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"[Lab10] Некоректні дані ({ex.ParamName}): {ex.Message}");
            }
        }
    }
}
