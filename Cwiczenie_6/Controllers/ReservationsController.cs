using Microsoft.AspNetCore.Mvc;
using Cwiczenie_6.Data;
using Cwiczenie_6.Models;

namespace Cwiczenie_6.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        IEnumerable<Reservation> reservations = InMemoryDataStore.Reservations;

        if (date.HasValue)
        {
            reservations = reservations.Where(r => r.Date == date.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            reservations = reservations.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        if (roomId.HasValue)
        {
            reservations = reservations.Where(r => r.RoomId == roomId.Value);
        }

        return Ok(reservations);
    }

    [HttpGet("{id}")]
    public ActionResult<Reservation> GetById(int id)
    {
        Reservation? reservation = InMemoryDataStore.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
        {
            return NotFound();
        }

        return Ok(reservation);
    }

    [HttpPost]
    public ActionResult<Reservation> Create([FromBody] Reservation reservation)
    {
        Room? room = InMemoryDataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);

        if (room == null)
        {
            return NotFound(new { message = "Sala o podanym Id nie istnieje." });
        }

        if (!room.IsActive)
        {
            return BadRequest(new { message = "Nie można dodać rezerwacji dla nieaktywnej sali." });
        }

        bool hasConflict = InMemoryDataStore.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            !r.Status.Equals("Anulowane", StringComparison.OrdinalIgnoreCase) &&
            reservation.StartTime < r.EndTime &&
            reservation.EndTime > r.StartTime);

        if (hasConflict)
        {
            return Conflict(new { message = "Rezerwacja koliduje czasowo z inną rezerwacją tej sali." });
        }

        int newId = InMemoryDataStore.Reservations.Any() ? InMemoryDataStore.Reservations.Max(r => r.Id) + 1 : 1;
        reservation.Id = newId;

        InMemoryDataStore.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id}")]
    public ActionResult<Reservation> Update(int id, [FromBody] Reservation updatedReservation)
    {
        Reservation? reservation = InMemoryDataStore.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
        {
            return NotFound();
        }

        Room? room = InMemoryDataStore.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);

        if (room == null)
        {
            return NotFound(new { message = "Sala o podanym Id nie istnieje." });
        }

        if (!room.IsActive)
        {
            return BadRequest(new { message = "Nie można przypisać rezerwacji do nieaktywnej sali." });
        }

        bool hasConflict = InMemoryDataStore.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == updatedReservation.RoomId &&
            r.Date == updatedReservation.Date &&
            !r.Status.Equals("Anulowane", StringComparison.OrdinalIgnoreCase) &&
            updatedReservation.StartTime < r.EndTime &&
            updatedReservation.EndTime > r.StartTime);

        if (hasConflict)
        {
            return Conflict(new { message = "Rezerwacja koliduje czasowo z inną rezerwacją tej sali." });
        }

        reservation.RoomId = updatedReservation.RoomId;
        reservation.OrganizerName = updatedReservation.OrganizerName;
        reservation.Topic = updatedReservation.Topic;
        reservation.Date = updatedReservation.Date;
        reservation.StartTime = updatedReservation.StartTime;
        reservation.EndTime = updatedReservation.EndTime;
        reservation.Status = updatedReservation.Status;

        return Ok(reservation);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        Reservation? reservation = InMemoryDataStore.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
        {
            return NotFound();
        }

        InMemoryDataStore.Reservations.Remove(reservation);

        return NoContent();
    }
} 