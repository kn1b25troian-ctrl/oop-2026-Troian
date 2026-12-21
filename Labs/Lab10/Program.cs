using TravelAgency;

var booking = new BookingService();
var seatsLeft = 2;
var departureDate = DateOnly.FromDateTime(DateTime.Today.AddDays(10));

booking.Book("TR-10", ref seatsLeft, 15000m, departureDate, 1);
booking.Book("TR-10", ref seatsLeft, 15000m, departureDate, 1);
booking.Book("TR-10", ref seatsLeft, 15000m, departureDate, 1);

namespace TravelAgency
{
    public sealed class NoAvailableSeatsException(string code, int seatsLeft)
        : Exception($"Для туру {code} більше немає вільних місць (залишок: {seatsLeft}).");

    public sealed class BookingService
    {
        public void Book(string code, ref int seatsLeft, decimal price, DateOnly departure, int count)
        {
            try
            {
                ValidateRequest(code, price, departure, count);

                if (seatsLeft < count)
                    throw new NoAvailableSeatsException(code, seatsLeft);

                seatsLeft -= count;
                Console.WriteLine($"[Lab10] Заброньовано {code} ({count} місць, {price:F2} грн) | вільних місць: {seatsLeft}");
            }
            catch (NoAvailableSeatsException ex)
            {
                Console.WriteLine($"[Lab10] {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Lab10] Помилка бронювання {code}: {ex.Message}");
            }
        }

        private static void ValidateRequest(string code, decimal price, DateOnly departure, int count)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Не вказано код туру.");

            if (count <= 0)
                throw new ArgumentException("Кількість місць має бути більшою за 0.");

            if (price <= 0m)
                throw new ArgumentException("Ціна туру має бути більшою за 0.");

            if (departure < DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Дата вильоту вже минула.");
        }
    }
}
