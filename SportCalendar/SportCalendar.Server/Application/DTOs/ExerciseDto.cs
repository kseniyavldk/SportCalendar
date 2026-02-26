using SportCalendar.Api.Domain.Enums;

namespace SportCalendar.Server.Application.DTOs
{
    public class ExerciseDto
    {
        public Guid Id { get; set; }
        public DateOnly Date { get; set; }
        public double Value { get; set; }
        public ExerciseStatus Status { get; set; }

        public int ActivityTypeId { get; set; }
        public string ActivityTypeName { get; set; } = "";
        public string Unit { get; set; } = "";
    }
}
