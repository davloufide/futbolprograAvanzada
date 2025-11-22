using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using proyectoFutbol.Data;
using proyectoFutbol.Models;

namespace proyectoFutbol.Controllers
{
    public class CompeticionsController : Controller
    {
        private readonly FutbolDbContext _context;

        public CompeticionsController(FutbolDbContext context)
        {
            _context = context;
        }

        // GET: Competicions
        public async Task<IActionResult> Index()
        {
            return View(await _context.Competicions.ToListAsync());
        }

        // GET: Competicions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var competicion = await _context.Competicions
                .FirstOrDefaultAsync(m => m.IdCompeticion == id);
            if (competicion == null)
            {
                return NotFound();
            }

            return View(competicion);
        }

        // GET: Competicions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Competicions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdCompeticion,Nombre,Tipo")] Competicion competicion)
        {
            //if (ModelState.IsValid)
            //{
            //    _context.Add(competicion);
            //    await _context.SaveChangesAsync();
            //    return RedirectToAction(nameof(Index));
            //}

            _context.Add(competicion);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));


            return View(competicion);
        }

        // GET: Competicions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var competicion = await _context.Competicions.FindAsync(id);
            if (competicion == null)
            {
                return NotFound();
            }
            return View(competicion);
        }

        // POST: Competicions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdCompeticion,Nombre,Tipo")] Competicion competicion)
        {
            if (id != competicion.IdCompeticion)
            {
                return NotFound();
            

            //    if (ModelState.IsValid)
            //    {
            //        try
            //        {
            //            _context.Update(competicion);
            //            await _context.SaveChangesAsync();
            //        }
            //        catch (DbUpdateConcurrencyException)
            //        {
            //            if (!CompeticionExists(competicion.IdCompeticion))
            //            {
            //                return NotFound();
            //            }
            //            else
            //            {
            //                throw;
            //            }
            //        }
            //        return RedirectToAction(nameof(Index));
            //    }
            //    return View(competicion);
            //}

            try
            {
                _context.Update(competicion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CompeticionExists(competicion.IdCompeticion))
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
            return View(competicion);
    }



        // GET: Competicions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var competicion = await _context.Competicions
                .FirstOrDefaultAsync(m => m.IdCompeticion == id);
            if (competicion == null)
            {
                return NotFound();
            }

            return View(competicion);
        }

        // POST: Competicions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var competicion = await _context.Competicions.FindAsync(id);
            if (competicion != null)
            {
                _context.Competicions.Remove(competicion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CompeticionExists(int id)
        {
            return _context.Competicions.Any(e => e.IdCompeticion == id);
        }
    }
}
