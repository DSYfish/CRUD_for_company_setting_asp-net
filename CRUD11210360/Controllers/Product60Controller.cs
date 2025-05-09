using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CRUD11210360.Data;
using CRUD11210360.Models;

namespace CRUD11210360.Controllers
{
    public class Product60Controller : Controller
    {
        private readonly MyProduct60Context _context;

        public Product60Controller(MyProduct60Context context)
        {
            _context = context;
        }

        public async Task <IActionResult> homepage() { 

            return _context.Product60!=null?
                View(await _context.Product60.ToListAsync()):Problem("null"); 
        }

        // GET: Product60
        public async Task<IActionResult> Index()
        {
              return _context.Product60 != null ? 
                          View(await _context.Product60.ToListAsync()) :
                          Problem("Entity set 'MyProduct60Context.Product60'  is null.");
        }

        // GET: Product60/Details/5
        public async Task<IActionResult> EditPage()
        {
            return _context.Product60 != null ?
                          View(await _context.Product60.ToListAsync()) :
                          Problem("null");
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Product60 == null)
            {
                return NotFound();
            }

            var product60 = await _context.Product60
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product60 == null)
            {
                return NotFound();
            }

            return View(product60);
        }

        // GET: Product60/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Product60/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,pNum,pName,pInprice,pPrice,pStore,pImg")] Product60 product60)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product60);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product60);
        }

        // GET: Product60/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Product60 == null)
            {
                return NotFound();
            }

            var product60 = await _context.Product60.FindAsync(id);
            if (product60 == null)
            {
                return NotFound();
            }
            return View(product60);
        }

        // POST: Product60/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,pNum,pName,pInprice,pPrice,pStore,pImg")] Product60 product60)
        {
            if (id != product60.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product60);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Product60Exists(product60.Id))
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
            return View(product60);
        }
        public async Task<IActionResult> DeletePage()
        {
            return _context.Product60 != null ?
                         View(await _context.Product60.ToListAsync()) :
                         Problem("null");
        }


        // GET: Product60/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Product60 == null)
            {
                return NotFound();
            }

            var product60 = await _context.Product60
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product60 == null)
            {
                return NotFound();
            }

            return View(product60);
        }

        // POST: Product60/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Product60 == null)
            {
                return Problem("Entity set 'MyProduct60Context.Product60'  is null.");
            }
            var product60 = await _context.Product60.FindAsync(id);
            if (product60 != null)
            {
                _context.Product60.Remove(product60);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Product60Exists(int id)
        {
          return (_context.Product60?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
