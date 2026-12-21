using TravelAgency;

Console.WriteLine("[Lab01] Інформаційна система туристичної агенції (Варіант 6)");

var tour = new Tour("TR-01", "Туреччина", "Анталья", 7, 18500m);
var client = new Client("Станіслав Троян", "stanislav@example.com");

Console.WriteLine($"[Lab01] Тур: {tour.Code} | {tour.Country}, {tour.City} | {tour.Days} дн. | {tour.Price:F2} грн");
Console.WriteLine($"[Lab01] Клієнт: {client.FullName} | {client.Email}");

namespace TravelAgency
{
    public class Tour
    {
        public string Code { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public int Days { get; set; }
        public decimal Price { get; set; }

        public Tour(string code, string country, string city, int days, decimal price)
        {
            Code = code;
            Country = country;
            City = city;
            Days = days;
            Price = price;
        }
    }

    public class Client
    {
        public string FullName { get; set; }
        public string Email { get; set; }

        public Client(string fullName, string email)
        {
            FullName = fullName;
            Email = email;
        }
    }
}
