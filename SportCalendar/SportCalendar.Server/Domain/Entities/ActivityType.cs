using System.Collections.Generic;

namespace SportCalendar.Api.Domain.Entities
{
    public class ActivityType
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Unit { get; set; } = null!;

        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    }
}