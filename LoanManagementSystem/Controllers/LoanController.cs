using LoanManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Controllers
{
    public class LoanController : Controller
    {
        private readonly AppDBContext appDBContext;
        public LoanController(AppDBContext appDBContext)
        {
            this.appDBContext = appDBContext;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.Customer = await appDBContext.Customers.ToListAsync();
            var loans = await appDBContext.Loans.ToListAsync();
            return View(loans);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            ViewBag.Customer = await appDBContext.Customers.ToListAsync();
            return View("AddEdit", new Models.Loan());
        }

        [HttpPost]
        public async Task<IActionResult> Add(Models.Loan loan)
        {
            if (ModelState.IsValid)
            {
                await appDBContext.Loans.AddAsync(loan);
                await appDBContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.Customer = await appDBContext.Customers.ToListAsync();
            return View(loan);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var loan = await appDBContext.Loans.FindAsync(id);
            if (loan == null)
            {
                return NotFound();
            }
            ViewBag.Customer = await appDBContext.Customers.ToListAsync();
            return View("AddEdit", loan);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Models.Loan loan)
        {
            if (ModelState.IsValid)
            {
                appDBContext.Loans.Update(loan);
                await appDBContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.Customer = await appDBContext.Customers.ToListAsync();
            return View(loan);
        }
    }
}
