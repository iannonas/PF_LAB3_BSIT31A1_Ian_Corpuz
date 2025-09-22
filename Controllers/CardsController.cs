using Microsoft.AspNetCore.Mvc;
using PF_LAB3_BSIT31A1_Ian_Corpuz.Data;
using PF_LAB3_BSIT31A1_Ian_Corpuz.Models;
using System.Linq;

namespace PF_LAB3_BSIT31A1_Ian_Corpuz.Controllers
{
    public class CardsController : Controller
    {
        private readonly GreedDbContext _context;

        public CardsController(GreedDbContext context)
        {
            _context = context;
        }

        // GET: Cards
        public IActionResult Index()
        {
            return View(_context.Cards.ToList());
        }

        // GET: Cards/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Cards/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Card card)
        {
            if (ModelState.IsValid)
            {
                _context.Add(card);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(card);
        }

        // GET: Cards/Details/5
        public IActionResult Details(int id)
        {
            var card = _context.Cards.FirstOrDefault(c => c.Id == id);
            if (card == null) return NotFound();
            return View(card);
        }

        // GET: Cards/Edit/5
        public IActionResult Edit(int id)
        {
            var card = _context.Cards.Find(id);
            if (card == null) return NotFound();
            return View(card);
        }

        // POST: Cards/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Card card)
        {
            if (id != card.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(card);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(card);
        }

        // GET: Cards/Delete/5
        public IActionResult Delete(int id)
        {
            var card = _context.Cards.Find(id);
            if (card == null) return NotFound();
            return View(card);
        }

        // POST: Cards/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var card = _context.Cards.Find(id);
            if (card != null)
            {
                _context.Cards.Remove(card);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
