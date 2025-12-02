using LoanManagementSystem.Data;
using LoanManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Controllers
{
    public class CustomerController : Controller
    {
        private readonly AppDBContext appDBContext;
        public CustomerController(AppDBContext appDBContext)
        {
            this.appDBContext = appDBContext;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await appDBContext.Customers.ToListAsync();
            return View(customers);
        }
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            return View("AddEdit", new Customer());
        }
        [HttpPost]
        public async Task<IActionResult> Add(Customer customer)
        {
            if (ModelState.IsValid)
            {

                await appDBContext.Customers.AddAsync(customer);
                await appDBContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(customer);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var customer = await appDBContext.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View("AddEdit", customer);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Customer customer)
        {
            if (ModelState.IsValid)
            {
                appDBContext.Customers.Update(customer);
                await appDBContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(customer);

        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var customer = await appDBContext.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            appDBContext.Customers.Remove(customer);
            await appDBContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
