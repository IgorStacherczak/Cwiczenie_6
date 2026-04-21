using Cwiczenie_6.Models;

namespace Cwiczenie_6.Data;

public static class InMemoryDataStore
{
    public static List<Room> Rooms
    {
        get;
    } = new()
    {
        new Room { Id = 1, Name = "Sala 1", BuildingCode = "A", Floor = 1, Capacity = 80, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Sala 2", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Sala 3", BuildingCode = "A", Floor = 0, Capacity = 18, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Sala 4", BuildingCode = "C", Floor = 3, Capacity = 40, HasProjector = true, IsActive = false },
        new Room { Id = 5, Name = "Sala 5", BuildingCode = "B", Floor = 1, Capacity = 30, HasProjector = false, IsActive = true }
    };

    public static List<Reservation> Reservations { get; } = new()
    {
        new Reservation
        {
            Id = 1,
            RoomId = 1,
            OrganizerName = "Robert Lewandowski",
            Topic = "Szkolenie C#",
            Date = new DateOnly(2026,5,10),
            StartTime = new TimeSpan(9,0,0),
            EndTime = new TimeSpan(11,0,0),
            Status = "Potwierdzone"
        }
    };
}