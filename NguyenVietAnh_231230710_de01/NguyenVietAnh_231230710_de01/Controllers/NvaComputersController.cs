using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NguyenVietAnh_231230710_de01.Models;

namespace NguyenVietAnh_231230710_de01.Controllers
{
    public class NvaComputersController : Controller
    {
        private readonly NvaContext _context;

        public NvaComputersController(NvaContext context)
        {
            _context = context;
        }

        // GET: NvaComputers
        public async Task<IActionResult> NvaIndex()
        {
            return View(await _context.NvaComputers.ToListAsync());
        }

        // GET: NvaComputers/Details/5
        public async Task<IActionResult> NvaDetails(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nvaComputer = await _context.NvaComputers
                .FirstOrDefaultAsync(m => m.nvaComId == id);
            if (nvaComputer == null)
            {
                return NotFound();
            }

            return View(nvaComputer);
        }

        // GET: NvaComputers/Create
        public IActionResult NvaCreate()
        {
            return View();
        }

        // POST: NvaComputers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NvaCreate([Bind("nvaComId,nvaComName,nvaComPrice,nvaComImage,nvaComStatus")] NvaComputer nvaComputer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(nvaComputer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(NvaIndex));
            }
            return View(nvaComputer);
        }

        // GET: NvaComputers/Edit/5
        public async Task<IActionResult> NvaEdit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nvaComputer = await _context.NvaComputers.FindAsync(id);
            if (nvaComputer == null)
            {
                return NotFound();
            }
            return View(nvaComputer);
        }

        // POST: NvaComputers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NvaEdit(long id, [Bind("nvaComId,nvaComName,nvaComPrice,nvaComImage,nvaComStatus")] NvaComputer nvaComputer)
        {
            if (id != nvaComputer.nvaComId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nvaComputer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NvaComputerExists(nvaComputer.nvaComId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(NvaIndex));
            }
            return View(nvaComputer);
        }

        // GET: NvaComputers/Delete/5
        public async Task<IActionResult> NvaDelete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nvaComputer = await _context.NvaComputers
                .FirstOrDefaultAsync(m => m.nvaComId == id);
            if (nvaComputer == null)
            {
                return NotFound();
            }

            return View(nvaComputer);
        }

        // POST: NvaComputers/Delete/5
        [HttpPost, ActionName("NvaDelete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NvaDeleteConfirmed(long id)
        {
            var nvaComputer = await _context.NvaComputers.FindAsync(id);
            if (nvaComputer != null)
            {
                _context.NvaComputers.Remove(nvaComputer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(NvaIndex));
        }

        private bool NvaComputerExists(long id)
        {
            return _context.NvaComputers.Any(e => e.nvaComId == id);
        }
    }
}
