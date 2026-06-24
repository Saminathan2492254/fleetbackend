using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MasterService.Models
{
    public class Master
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; } // Auto-incrementing primary key to allow duplicate vehicle types

        [Required]
        public string? Type { get; set; } // E.g., 'SUV', 'HeavyTruck'

        [Required]
        public string? NameOfService { get; set; } // E.g., 'General Service', 'Water Service'

        public string? Description { get; set; }

        public int FreqDays { get; set; } // Used for day-interval schedules

        public int FreqKm { get; set; }
    }
}