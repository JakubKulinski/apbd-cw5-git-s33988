using Microsoft.AspNetCore.Mvc;
using apbd_cw5_git_s33988.Models;
using apbd_cw5_git_s33988.Data;

namespace apbd_cw5_git_s33988.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Reservation>> GetAll([FromQuery] DateOnly? date, [FromQuery] string? status, [FromQuery] int? roomId)
        {
            IEnumerable<Reservation> reservations = AppData.Reservations;

            if (date.HasValue)
            {
                reservations = reservations.Where(r => r.Date == date.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                reservations = reservations.Where(r =>
                    r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            }

            if (roomId.HasValue)
            {
                reservations = reservations.Where(r => r.RoomId == roomId.Value);
            }

            return Ok(reservations);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Reservation> GetById(int id)
        {
            var reservation = AppData.Reservations.FirstOrDefault(r => r.Id == id);

            if (reservation == null)
            {
                return NotFound();
            }

            return Ok(reservation);
        }

        [HttpPost]
        public ActionResult<Reservation> Create([FromBody] Reservation reservation)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }
            
            if (reservation.EndTime <= reservation.StartTime)
            {
                return BadRequest("EndTime musi być późniejsze niż StartTime.");
            }

            var room = AppData.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);

            if (room == null)
            {
                return BadRequest("Nie można dodać rezerwacji dla nieistniejącej sali.");
            }

            if (!room.IsActive)
            {
                return BadRequest("Nie można dodać rezerwacji dla nieaktywnej sali.");
            }

            bool hasConflict = AppData.Reservations.Any(r =>
                r.RoomId == reservation.RoomId &&
                r.Date == reservation.Date &&
                r.Status.ToLower() != "cancelled" &&
                reservation.StartTime < r.EndTime &&
                reservation.EndTime > r.StartTime);

            if (hasConflict)
            {
                return Conflict("Rezerwacja koliduje czasowo z istniejącą rezerwacją tej samej sali.");
            }

            reservation.Id = AppData.Reservations.Any() ? AppData.Reservations.Max(r => r.Id) + 1 : 1;
            AppData.Reservations.Add(reservation);

            return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
        }

        [HttpPut("{id:int}")]
        public ActionResult<Reservation> Update(int id, [FromBody] Reservation updatedReservation)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }
            
            if (updatedReservation.EndTime <= updatedReservation.StartTime)
            {
                return BadRequest("EndTime musi być późniejsze niż StartTime.");
            }

            var existingReservation = AppData.Reservations.FirstOrDefault(r => r.Id == id);

            if (existingReservation == null)
            {
                return NotFound();
            }

            var room = AppData.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);

            if (room == null)
            {
                return BadRequest("Nie można przypisać rezerwacji do nieistniejącej sali.");
            }

            if (!room.IsActive)
            {
                return BadRequest("Nie można przypisać rezerwacji do nieaktywnej sali.");
            }

            bool hasConflict = AppData.Reservations.Any(r =>
                r.Id != id &&
                r.RoomId == updatedReservation.RoomId &&
                r.Date == updatedReservation.Date &&
                r.Status.ToLower() != "cancelled" &&
                updatedReservation.StartTime < r.EndTime &&
                updatedReservation.EndTime > r.StartTime);

            if (hasConflict)
            {
                return Conflict("Zaktualizowana rezerwacja koliduje czasowo z inną rezerwacją.");
            }

            existingReservation.RoomId = updatedReservation.RoomId;
            existingReservation.OrganizerName = updatedReservation.OrganizerName;
            existingReservation.Topic = updatedReservation.Topic;
            existingReservation.Date = updatedReservation.Date;
            existingReservation.StartTime = updatedReservation.StartTime;
            existingReservation.EndTime = updatedReservation.EndTime;
            existingReservation.Status = updatedReservation.Status;

            return Ok(existingReservation);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var reservation = AppData.Reservations.FirstOrDefault(r => r.Id == id);

            if (reservation == null)
            {
                return NotFound();
            }

            AppData.Reservations.Remove(reservation);
            return NoContent();
        }
    }
}
