using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBankSystem.Models;

namespace OnlineBankSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly OnlineBankDbContext _context;

        public HomeController(OnlineBankDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Payments()
        {
            var allPayments = await _context.Payments.ToListAsync();
            var totalPaid = allPayments.Sum(x => x.AmountPaid);
            ViewBag.TotalPaid = totalPaid;

            return View(allPayments);
        }

        public async Task<IActionResult> CreateEditPayment(int? id)
        {
            if (id != null)
            {
                var paymentInDb = await _context.Payments.FindAsync(id);
                if (paymentInDb == null)
                {
                    return NotFound();
                }
                return View(paymentInDb);
            }

            // Generate unique PaymentId (example: PAY-20250919-8F4A2)
            string newPaymentId = $"PAY-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 5).ToUpper()}";

            var newPayment = new Payment
            {
                PaymentId = newPaymentId,
                PaymentDate = DateTime.Now,
                AccountHolder = string.Empty,
                Biller = string.Empty,
                Status = string.Empty
            };

            return View(newPayment);
        }

        public async Task<IActionResult> DeletePayment(int id)
        {
            var paymentInDb = await _context.Payments.FindAsync(id);

            if (paymentInDb == null)
            {
                return NotFound();
            }

            _context.Payments.Remove(paymentInDb);
            await _context.SaveChangesAsync();

            return RedirectToAction("Payments");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEditPaymentForm(Payment model)
        {
            if (model.Id == 0)
            {
                // Always regenerate a PaymentId just to be safe
                model.PaymentId = $"PAY-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 5).ToUpper()}";
                _context.Payments.Add(model);
            }
            else
            {
                _context.Payments.Update(model);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Payments");
        }
    }
}
