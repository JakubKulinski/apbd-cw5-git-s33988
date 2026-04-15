using System.ComponentModel.DataAnnotations;

namespace apbd_cw5_git_s33988.Models;

public class Reservation
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "RoomId musi być większe od zera.")]
    public int RoomId { get; set; }

    [Required(ErrorMessage = "OrganizerName jest wymagane.")]
    public string OrganizerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Topic jest wymagane.")]
    public string Topic { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date jest wymagane.")]
    public DateOnly Date { get; set; }

    [Required(ErrorMessage = "StartTime jest wymagane.")]
    public TimeOnly StartTime { get; set; }

    [Required(ErrorMessage = "EndTime jest wymagane.")]
    public TimeOnly EndTime { get; set; }

    [Required(ErrorMessage = "Status jest wymagany.")]
    public string Status { get; set; } = string.Empty;
}