# ООП на C# / .NET — Туристична агенція (Варіант 6)

**Виконав:** Троян Станіслав  
**Група:** KN1-B25  
**Середовище:** Visual Studio / JetBrains Rider, .NET 10 (`net10.0`)

---

## Опис проєкту
Навчальний репозиторій із самодостатніми консолями реалізації лабораторних робіт №1–№10 з об'єктно-орієнтованого програмування на мові C# для предметної області **«Туристична агенція»**.

Кожна лабораторна робота винесена в окрему папку з власним `.csproj` та `Program.cs` — без зайвих папок `Models/` та `Report/` і без конфліктів між сусідніми лабами.

---

## Структура репозиторію

```text
TravelAgency-OOP-2026/
├── .gitignore
├── README.md
└── Labs/
    ├── Lab01/
    │   ├── TravelAgency.Lab01.csproj
    │   └── Program.cs
    ├── Lab02/
    │   ├── TravelAgency.Lab02.csproj
    │   └── Program.cs
    ├── Lab03/
    ├── Lab04/
    ├── Lab05/
    ├── Lab06/
    ├── Lab07/
    ├── Lab08/
    ├── Lab09/
    └── Lab10/
```

---

## Перелік лабораторних робіт

| № | Папка | Тема та основний зміст |
| :-: | :--- | :--- |
| 01 | `Labs/Lab01` | Основи C# та базові класи предметної області (`Tour`, `Client`) |
| 02 | `Labs/Lab02` | Інкапсуляція, валідація даних, `IsAvailable`, `BookTour()`, `CancelBooking()` |
| 03 | `Labs/Lab03` | Успадкування та поліморфізм (`BeachTour`, `ExcursionTour`, `AdventureTour`) |
| 04 | `Labs/Lab04` | Інтерфейси та композиція (`IBookable`, `TravelBooking`) |
| 05 | `Labs/Lab05` | Узагальнені типи (`OperationResult<T>`, `TourOps.ChooseBy`, `DescribeTour`) |
| 06 | `Labs/Lab06` | Колекції .NET (`Repository<T>`, `Dictionary`, `Queue`, `yield return`) |
| 07 | `Labs/Lab07` | LINQ-запити: фільтрація, сортування, проєкція та групування |
| 08 | `Labs/Lab08` | Делегати, лямбда-вирази та події (`TourFilter`, `AvailabilityChanged`) |
| 09 | `Labs/Lab09` | Сучасні можливості C# (`record`, `record struct`, pattern matching, ranges) |
| 10 | `Labs/Lab10` | Обробка винятків та надійність (`NoAvailableSeatsException`, `BookingService`) |

---

## Як запустити будь-яку лабораторну

### Через термінал (.NET CLI)
```bash
dotnet run --project Labs/Lab01/TravelAgency.Lab01.csproj
```
*(замініть `Lab01` на потрібний номер, наприклад `Lab05` або `Lab10`)*

### Через Visual Studio / JetBrains Rider
1. Відкрийте потрібний файл `Labs/LabXX/TravelAgency.LabXX.csproj`.
2. Запустіть проєкт (`F5` або кнопка **Run**).
