using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystem.Models
{
    public class Customer
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
    }
}
