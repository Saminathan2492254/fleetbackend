using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScheduleService.Models
{
    public class ServiceSchedule
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string ServiceId { get; set; } = Guid.NewGuid().ToString(); // Assign in C#
        //public string ServiceId { get; set; }
        public string RegId { get; set; }
        public string Type { get; set; }
        public string Model { get; set; }

        public string NameOfService { get; set; }
        public string Description { get; set; }
       
        public int Kilometer { get; set; }
        public DateTime LastServiceDate { get; set; }
        public DateTime ScheduleDate { get; set; }
        public string Status { get; set; }


    }
}
