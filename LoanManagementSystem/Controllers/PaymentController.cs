using LoanManagementSystem.Data;
using LoanManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Controllers
{
    public class PaymentController : Controller
    {
        private readonly AppDBContext appDBContext;
        public PaymentController(AppDBContext appDBContext)
        {
            this.appDBContext = appDBContext;
        }
        public IActionResult Index()
        {

            return View();
        }

        [HttpGet]
        public IActionResult AddEdit(int loanId, int? id)
        {
            Payment payment = new Payment();

            if (id.HasValue)   // Edit payment
            {
                payment = appDBContext.Payments.FirstOrDefault(x => x.Id == id.Value);
            }
            else               // Add new payment
            {
                payment.LoanId = loanId;
                var loan = appDBContext.Loans.Find(loanId);
                payment.PaymentDate = DateTime.Today;
                // Late Fee Logic
                if (loan.DueDate < DateTime.Today)
                {
                    var lateDays = (DateTime.Today - loan.DueDate).Days;
                    payment.LateFee = lateDays * 20;   // 20 Rs per day
                }
            }

            return View(payment);            
        }
        [HttpPost]
        public IActionResult AddEdit(Payment payment)
        {
            if (!ModelState.IsValid)
                return View(payment);

            var loan = appDBContext.Loans.FirstOrDefault(x => x.Id == payment.LoanId);

            if (loan == null)
                return NotFound();

            // --- Late Fee Calculation ---
            if (loan.DueDate < DateTime.Today)
            {
                var lateDays = (DateTime.Today - loan.DueDate).Days;
                payment.LateFee = lateDays * 20;
            }
            else
            {
                payment.LateFee = 0;
            }

            if (payment.Id == 0)
            {
                // --- NEW PAYMENT ---
                payment.PaymentDate = DateTime.Now;
                appDBContext.Payments.Add(payment);

                // Deduct amount + late fee from Balance
                loan.Balance -= (payment.Amount + payment.LateFee);
            }
            else
            {
                // --- UPDATE PAYMENT ---
                var oldPayment = appDBContext.Payments.FirstOrDefault(x => x.Id == payment.Id);

                if (oldPayment == null)
                    return NotFound();

                // Reverse previous payment
                loan.Balance += (oldPayment.Amount + oldPayment.LateFee);

                // Apply new payment
                loan.Balance -= (payment.Amount + payment.LateFee);

                // Update payment
                oldPayment.Amount = payment.Amount;
                oldPayment.LateFee = payment.LateFee;
                oldPayment.PaymentDate = DateTime.Now;
            }

            // --- Update Loan Status ---
            if (loan.Balance <= 0)
            {
                loan.Balance = 0; // avoid negative
                loan.Status = "Paid";
            }
            else if (loan.DueDate < DateTime.Today)
            {
                loan.Status = "Overdue";
            }
            else
            {
                loan.Status = "Pending";
            }

            appDBContext.SaveChanges();

            return RedirectToAction("Index", "Loan");
        }

    }
}
