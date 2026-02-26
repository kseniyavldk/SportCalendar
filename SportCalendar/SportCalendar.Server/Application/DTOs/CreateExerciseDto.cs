namespace SportCalendar.Server.Application.DTOs
{
    public class CreateExerciseDto
    {
        public DateOnly Date { get; set; }
        public int ActivityTypeId { get; set; }
        public double Value { get; set; }
    }
}
