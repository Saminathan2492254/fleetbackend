namespace VehicleService.DTOs
{
    public class ScheduleServiceDTO
    {
        public string ServiceId { get; set; }
        public string RegId { get; set; }
        public string Type { get; set; }
        public string Model { get; set; }
        public string NameOfService { get; set; }
        public string Description { get; set; }
        public DateTime ScheduleDate { get; set; }
        public int Kilometer { get; set; }
        public string Status { get; set; }

        public DateTime LastServiceDate { get; set; }
        public DateTime ScheduledDate { get; set; }
    }
}
