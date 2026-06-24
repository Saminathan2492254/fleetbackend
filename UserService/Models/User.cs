using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserService.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string Employee_Id { get; set; }
        [Required]
        public string Email_Id { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty; // Store Hashed Passwords, never plain-text!
        [Required]
        public string Role { get; set; } = string.Empty; // "FleetManager" or "Technician"
    }

    
}