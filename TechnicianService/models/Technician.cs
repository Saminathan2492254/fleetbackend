using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechnicianService.models
{
    public class Technician
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string TechnicianId { get; set; }   
        public string TechnicianName { get; set; }
        public string TechnicianSkill { get; set; }

        public string Email_Id { get; set; }

    }
}
