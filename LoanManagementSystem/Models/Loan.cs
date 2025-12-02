using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.Models
{
    public class Loan
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Id")]
        public int CustomerId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal LoanAmount { get; set; }
        public decimal Balance { get; set; }
        public string Status { get; set; }
        public Customer? Customer { get; set; }
    }
}
