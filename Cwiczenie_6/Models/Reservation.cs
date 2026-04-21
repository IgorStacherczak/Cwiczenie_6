using System.ComponentModel.DataAnnotations;

namespace Cwiczenie_6.Models;

public class Reservation : IValidatableObject
{
    public int Id
    {
        get; set;
    }

    public int RoomId
    {
        get; set;
    }

    [Required]
    public string OrganizerName
    {
        get; set;
    } = string.Empty;

    [Required]
    public string Topic
    {
        get; set;
    } = string.Empty;

    public DateOnly Date
    {
        get; set;
    }

    public TimeSpan StartTime
    {
        get; set;
    }

    public TimeSpan EndTime
    {
        get; set;
    }

    [Required]
    public string Status
    {
        get; set;
    } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "Nie działa, czas się nie zgadza");
        }
    }
}