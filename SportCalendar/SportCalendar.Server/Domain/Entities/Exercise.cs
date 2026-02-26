using System;
using SportCalendar.Api.Domain.Enums;

namespace SportCalendar.Api.Domain.Entities
{
    public class Exercise
    {
        public Guid Id { get; set; }

        public DateOnly Date { get; set; }     
        public int ActivityTypeId { get; set; }

        public double Value { get; set; }
        public ExerciseStatus Status { get; set; } = ExerciseStatus.Planned;

        public ActivityType ActivityType { get; set; } = null!;
    }
}