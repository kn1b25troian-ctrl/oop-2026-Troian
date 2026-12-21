# TravelAgency OOP — Варіант 6 (C# / .NET 10)

- **Студент:** Троян Станіслав
- **Група:** KN1-B25
- **Середовище:** Visual Studio / JetBrains Rider, .NET 10 (`net10.0`)

Самодостатні консольні проєкти лабораторних робіт №1–№10 з ООП для предметної області **«Туристична агенція»** (без папок `Models/` та `Report/`).

## Лабораторні роботи

| № | Умова лабораторної | Код |
| :-: | :--- | :--- |
| 01 | Створити базові класи предметної області (`Tour`, `Client`) та перевірити їхню роботу в консолі. | [Program.cs](Labs/Lab01/Program.cs) · [csproj](Labs/Lab01/TravelAgency.Lab01.csproj) |
| 02 | Реалізувати інкапсуляцію й валідацію полів (`IsAvailable`, `BookTour()`, `CancelBooking()`), обробити некоректні значення. | [Program.cs](Labs/Lab02/Program.cs) · [csproj](Labs/Lab02/TravelAgency.Lab02.csproj) |
| 03 | Побудувати ієрархію успадкування та поліморфний розрахунок вартості (`BeachTour`, `ExcursionTour`, `AdventureTour`). | [Program.cs](Labs/Lab03/Program.cs) · [csproj](Labs/Lab03/TravelAgency.Lab03.csproj) |
| 04 | Винести контракти в інтерфейс (`IBookable`) та реалізувати композицію/бронювання (`TravelBooking`). | [Program.cs](Labs/Lab04/Program.cs) · [csproj](Labs/Lab04/TravelAgency.Lab04.csproj) |
| 05 | Реалізувати узагальнені типи й методи (`OperationResult<T>`, `TourOps.ChooseBy`, `DescribeTour`). | [Program.cs](Labs/Lab05/Program.cs) · [csproj](Labs/Lab05/TravelAgency.Lab05.csproj) |
| 06 | Організувати зберігання та чергу заявок за допомогою колекцій .NET (`Repository<T>`, `Dictionary`, `Queue`, `yield return`). | [Program.cs](Labs/Lab06/Program.cs) · [csproj](Labs/Lab06/TravelAgency.Lab06.csproj) |
| 07 | Виконати вибірку, фільтрацію, сортування, проєкцію та групування даних засобами LINQ. | [Program.cs](Labs/Lab07/Program.cs) · [csproj](Labs/Lab07/TravelAgency.Lab07.csproj) |
| 08 | Реалізувати делегати, лямбда-вирази та події сповіщення (`TourFilter`, `AvailabilityChanged`). | [Program.cs](Labs/Lab08/Program.cs) · [csproj](Labs/Lab08/TravelAgency.Lab08.csproj) |
| 09 | Застосувати сучасні можливості C# (`record`, `record struct`, pattern matching, ranges). | [Program.cs](Labs/Lab09/Program.cs) · [csproj](Labs/Lab09/TravelAgency.Lab09.csproj) |
| 10 | Реалізувати обробку винятків і контроль вільних місць (`NoAvailableSeatsException`, `BookingService`). | [Program.cs](Labs/Lab10/Program.cs) · [csproj](Labs/Lab10/TravelAgency.Lab10.csproj) |

## Запуск

```bash
dotnet run --project Labs/Lab01/TravelAgency.Lab01.csproj
