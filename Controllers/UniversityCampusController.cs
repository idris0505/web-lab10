using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UniversityPortal.Data;
using UniversityPortal.Models;

namespace UniversityPortal.Controllers
{
    public class UniversityCampusController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UniversityCampusController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: UniversityCampus
        public async Task<IActionResult> Index()
        {
              return _context.UniversityCampuses != null ? 
                          View(await _context.UniversityCampuses.ToListAsync()) :
                          Problem("Entity set 'ApplicationDbContext.UniversityCampuses'  is null.");
        }

        // GET: UniversityCampus/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.UniversityCampuses == null)
            {
                return NotFound();
            }

            var universityCampus = await _context.UniversityCampuses
                .FirstOrDefaultAsync(m => m.Id == id);
            if (universityCampus == null)
            {
                return NotFound();
            }

            return View(universityCampus);
        }

        // GET: UniversityCampus/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: UniversityCampus/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] UniversityCampus universityCampus)
        {
            if (ModelState.IsValid)
            {
                _context.Add(universityCampus);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(universityCampus);
        }

        // GET: UniversityCampus/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.UniversityCampuses == null)
            {
                return NotFound();
            }

            var universityCampus = await _context.UniversityCampuses.FindAsync(id);
            if (universityCampus == null)
            {
                return NotFound();
            }
            return View(universityCampus);
        }

        // POST: UniversityCampus/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] UniversityCampus universityCampus)
        {
            if (id != universityCampus.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(universityCampus);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UniversityCampusExists(universityCampus.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(universityCampus);
        }

        // GET: UniversityCampus/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.UniversityCampuses == null)
            {
                return NotFound();
            }

            var universityCampus = await _context.UniversityCampuses
                .FirstOrDefaultAsync(m => m.Id == id);
            if (universityCampus == null)
            {
                return NotFound();
            }

            return View(universityCampus);
        }

        // POST: UniversityCampus/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.UniversityCampuses == null)
            {
                return Problem("Entity set 'ApplicationDbContext.UniversityCampuses'  is null.");
            }
            var universityCampus = await _context.UniversityCampuses.FindAsync(id);
            if (universityCampus != null)
            {
                _context.UniversityCampuses.Remove(universityCampus);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UniversityCampusExists(int id)
        {
          return (_context.UniversityCampuses?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
