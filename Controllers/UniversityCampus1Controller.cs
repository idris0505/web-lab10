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
    public class UniversityCampus1Controller : Controller
    {
        private readonly ApplicationDbContext _context;

        public UniversityCampus1Controller(ApplicationDbContext context)
        {
            _context = context;
        }

      
        public async Task<IActionResult> Index()
        {
              return _context.UniversityCampuses != null ? 
                          View(await _context.UniversityCampuses.ToListAsync()) :
                          Problem("Entity set 'ApplicationDbContext.UniversityCampuses'  is null.");
        }

     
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

       
        public IActionResult Create()
        {
            return View();
        }

      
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
