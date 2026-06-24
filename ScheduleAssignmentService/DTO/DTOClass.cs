namespace ScheduleAssignmentService.DTO
{
    public class DTOClass
    {
    }

    public class CreateAssignmentDTO
    {
        public string ServiceId { get; set; }
        public string TechnicianId { get; set; }
    }

    public class ScheduleDetailsDTO
    {
        public string RegId { get; set; }
        public string NameOfService { get; set; }
        public string Description { get; set; }
        public DateTime ScheduleDate { get; set; }
        public int Kilometer { get; set; } // Maps to your Schedule model's Kilometer property

        public string Status { get; set; }
    }

    // Matches data structure inside TechnicianService
    public class TechnicianDetailsDTO
    {
        public string TechnicianId { get; set; }
        public string Name { get; set; }

        public string Skill { get; set; }
    }
}
