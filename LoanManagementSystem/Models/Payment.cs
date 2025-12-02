using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }
        
        [ForeignKey("Id")]
        public int LoanId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal LateFee { get; set; }
        public decimal Amount { get; set; }

        public Loan? Loan { get; set; }
        
    }
}
