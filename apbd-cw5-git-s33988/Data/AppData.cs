using apbd_cw5_git_s33988.Models;

namespace apbd_cw5_git_s33988.Data;

public static class AppData
{
    private static bool _zainicjalizowano;
    public static List<Room> Rooms { get; } = [];
    public static List<Reservation> Reservations { get; } = [];

    public static void Initialize()
    {
        if (_zainicjalizowano)
        {
            return;
        }
        
        Rooms.AddRange(
        [
            new Room { Id = 1, Name = "Sala A101", BuildingCode = "A", Floor = 1, Capacity = 20, HasProjector = true, IsActive = true },
            new Room { Id = 2, Name = "Sala A203", BuildingCode = "A", Floor = 2, Capacity = 30, HasProjector = true, IsActive = true },
            new Room { Id = 3, Name = "Lab B105", BuildingCode = "B", Floor = 1, Capacity = 16, HasProjector = false, IsActive = true },
            new Room { Id = 4, Name = "Sala C301", BuildingCode = "C", Floor = 3, Capacity = 40, HasProjector = true, IsActive = false },
            new Room { Id = 5, Name = "Warsztat B210", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = false, IsActive = true }
        ]);

        Reservations.AddRange(
        [
            new Reservation { Id = 1, RoomId = 1, OrganizerName = "Anna Kowalska", Topic = "Warsztaty z REST", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(11, 0), Status = "confirmed" },
            new Reservation { Id = 2, RoomId = 2, OrganizerName = "Jan Nowak", Topic = "Konsultacje projektowe", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(12, 0), EndTime = new TimeOnly(13, 30), Status = "planned" },
            new Reservation { Id = 3, RoomId = 3, OrganizerName = "Maria Wiśniewska", Topic = "Szkolenie C#", Date = new DateOnly(2026, 5, 11), StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(10, 30), Status = "confirmed" },
            new Reservation { Id = 4, RoomId = 5, OrganizerName = "Piotr Zieliński", Topic = "Warsztaty HTTP", Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(16, 0), Status = "cancelled" },
            new Reservation { Id = 5, RoomId = 1, OrganizerName = "Ewa Kamińska", Topic = "Spotkanie organizacyjne", Date = new DateOnly(2026, 5, 13), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(11, 30), Status = "planned" }
        ]);
        
        _zainicjalizowano = true;
    }
}