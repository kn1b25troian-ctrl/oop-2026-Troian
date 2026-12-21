using TravelAgency;

var repo = new Repository<Tour>();
var catalog = new TourCatalog();

var t1 = new Tour(1, "TR-1", "Туреччина", "Кемер", 16000m);
var t2 = new Tour(2, "TR-2", "Туреччина", "Бодрум", 18000m);

repo.Add(t1);
repo.Add(t2);
catalog.Add(t1);
catalog.Add(t2);
catalog.Enqueue(new BookingRequest(1, "Станіслав Троян"));

var nextClient = catalog.Dequeue()?.Client ?? "немає";
Console.WriteLine($"[Lab06] У сховищі {repo.Count} тури, черга={nextClient}");
foreach (var t in catalog.ByCountry("Туреччина"))
    Console.WriteLine($"[Lab06] {t.Code} — {t.City}");

namespace TravelAgency
{
    public sealed record Tour(int Id, string Code, string Country, string City, decimal Price);
    public sealed record BookingRequest(int TourId, string Client);

    public sealed class Repository<T>
    {
        private readonly List<T> _items = [];
        public int Count => _items.Count;
        public void Add(T item) => _items.Add(item);
        public bool Remove(T item) => _items.Remove(item);
        public IReadOnlyList<T> GetAll() => _items;
    }

    public sealed class TourCatalog
    {
        private readonly Dictionary<int, Tour> _byId = new();
        private readonly Queue<BookingRequest> _queue = new();

        public void Add(Tour tour) => _byId[tour.Id] = tour;
        public void Enqueue(BookingRequest req) => _queue.Enqueue(req);
        public BookingRequest? Dequeue() => _queue.Count > 0 ? _queue.Dequeue() : null;

        public IEnumerable<Tour> ByCountry(string country)
        {
            foreach (var tour in _byId.Values)
                if (tour.Country.Equals(country, StringComparison.OrdinalIgnoreCase))
                    yield return tour;
        }
    }
}
