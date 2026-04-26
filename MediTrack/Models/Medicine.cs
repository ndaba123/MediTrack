using SQLite;

namespace MediTrack.Models
{
    public class Medicine
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Dosage { get; set; } = string.Empty;

        public string Frequency { get; set; } = string.Empty;

        public TimeSpan ScheduledTime { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool IsTaken { get; set; }
        public string DisplayDosage => $"Dosage: {Dosage}";
        public string DisplayFrequency => $"Frequency: {Frequency}";
        public string DisplayTime => $"Time: {ScheduledTime:hh\\:mm}";
        public string DisplayStatus
        {
            get
            {
                if (IsTaken)
                {
                    return "Taken";
                }
                else
                {
                    return "Missed";
                }
            }
        }
    }
}