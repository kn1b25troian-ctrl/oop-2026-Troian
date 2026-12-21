using TravelAgency;

var tour = new ManagedTour("TR-08", 2, 17500m);
var waitlist = new Waitlist();
tour.AvailabilityChanged += waitlist.OnChanged;

tour.ReserveSeat();
tour.ReserveSeat();

TourFilter isBudget = t => t.Price <= 20000m;
Func<ManagedTour, decimal> discount = t => t.Price * 0.9m;

Console.WriteLine($"[Lab08] Бюджетний={(isBudget(tour) ? "так" : "ні")}, зі знижкою={discount(tour):F2} грн");
Console.WriteLine($"[Lab08] Подій у списку очікування: {waitlist.Events.Count}");

namespace TravelAgency
{
    public sealed record SeatEventArgs(string Code, int SeatsLeft);
    public delegate bool TourFilter(ManagedTour tour);

    public sealed class ManagedTour(string code, int seats, decimal price)
    {
        private int _seats = seats;
        public string Code { get; } = code;
        public decimal Price { get; } = price;
        public event EventHandler<SeatEventArgs>? AvailabilityChanged;

        public void ReserveSeat()
        {
            if (_seats <= 0) return;
            _seats--;
            AvailabilityChanged?.Invoke(this, new SeatEventArgs(Code, _seats));
        }
    }

    public sealed class Waitlist
    {
        public List<string> Events { get; } = [];
        public void OnChanged(object? sender, SeatEventArgs e) => Events.Add($"{e.Code}:{e.SeatsLeft}");
    }
}
