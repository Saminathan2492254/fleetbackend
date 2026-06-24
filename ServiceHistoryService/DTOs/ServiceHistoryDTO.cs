using System.Diagnostics.Contracts;

namespace ServiceHistoryService.DTOs
{
    public class ServiceHisDTO
    {
        public string RegId { get; set; }
        public string TechnicianId { get; set; }
        public string ServiceId { get; set; }
       
    }

    public class ServiceHistDTO
    {
        public string AssignmentId { get; set; }
    }

    public class CreateServiceHistoryDTO
    {
        public string ServiceId { get; set; }
        public string ServiceType { get; set; }
        public double TotalLabourCost { get; set; }
        public double TotalPartsCost { get; set; }
    }
}
