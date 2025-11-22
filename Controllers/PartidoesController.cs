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
    public class PartidoesController : Controller
    {
        private readonly FutbolDbContext _context;

        public PartidoesController(FutbolDbContext context)
        {
            _context = context;
        }

        // GET: Partidoes
        public async Task<IActionResult> Index()
        {
            var futbolDbContext = _context.Partidos.Include(p => p.IdCompeticionNavigation).Include(p => p.IdEquipoLocalNavigation).Include(p => p.IdEquipoVisitanteNavigation);
            return View(await futbolDbContext.ToListAsync());
        }

        // GET: Partidoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var partido = await _context.Partidos
                .Include(p => p.IdCompeticionNavigation)
                .Include(p => p.IdEquipoLocalNavigation)
                .Include(p => p.IdEquipoVisitanteNavigation)
                .FirstOrDefaultAsync(m => m.IdPartido == id);
            if (partido == null)
            {
                return NotFound();
            }

            return View(partido);
        }

        // GET: Partidoes/Create
        public IActionResult Create()
        {
            ViewData["IdCompeticion"] = new SelectList(_context.Competicions, "IdCompeticion", "IdCompeticion");
            ViewData["IdEquipoLocal"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo");
            ViewData["IdEquipoVisitante"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo");
            return View();
        }

        // POST: Partidoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdPartido,IdCompeticion,IdEquipoLocal,IdEquipoVisitante,FechaHora,Sede,MarcadorLocal,MarcadorVisita")] Partido partido)
        {
            //if (ModelState.IsValid)
            //{
            //    _context.Add(partido);
            //    await _context.SaveChangesAsync();
            //    return RedirectToAction(nameof(Index));
            //}

            _context.Add(partido);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

            ViewData["IdCompeticion"] = new SelectList(_context.Competicions, "IdCompeticion", "IdCompeticion", partido.IdCompeticion);
            ViewData["IdEquipoLocal"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", partido.IdEquipoLocal);
            ViewData["IdEquipoVisitante"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", partido.IdEquipoVisitante);
            return View(partido);
        }

        // GET: Partidoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var partido = await _context.Partidos.FindAsync(id);
            if (partido == null)
            {
                return NotFound();
            }
            ViewData["IdCompeticion"] = new SelectList(_context.Competicions, "IdCompeticion", "IdCompeticion", partido.IdCompeticion);
            ViewData["IdEquipoLocal"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", partido.IdEquipoLocal);
            ViewData["IdEquipoVisitante"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", partido.IdEquipoVisitante);
            return View(partido);
        }

        // POST: Partidoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdPartido,IdCompeticion,IdEquipoLocal,IdEquipoVisitante,FechaHora,Sede,MarcadorLocal,MarcadorVisita")] Partido partido)
        {
            if (id != partido.IdPartido)
            {
                return NotFound();
            }

            //if (ModelState.IsValid)
            //{
            //    try
            //    {
            //        _context.Update(partido);
            //        await _context.SaveChangesAsync();
            //    }
            //    catch (DbUpdateConcurrencyException)
            //    {
            //        if (!PartidoExists(partido.IdPartido))
            //        {
            //            return NotFound();
            //        }
            //        else
            //        {
            //            throw;
            //        }
            //    }
            //    return RedirectToAction(nameof(Index));
            //}

            try
                {
                    _context.Update(partido);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PartidoExists(partido.IdPartido))
                    {
                       return NotFound();
                    }
                   else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            ViewData["IdCompeticion"] = new SelectList(_context.Competicions, "IdCompeticion", "IdCompeticion", partido.IdCompeticion);
            ViewData["IdEquipoLocal"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", partido.IdEquipoLocal);
            ViewData["IdEquipoVisitante"] = new SelectList(_context.Equipos, "IdEquipo", "IdEquipo", partido.IdEquipoVisitante);
            return View(partido);
        }

        // GET: Partidoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var partido = await _context.Partidos
                .Include(p => p.IdCompeticionNavigation)
                .Include(p => p.IdEquipoLocalNavigation)
                .Include(p => p.IdEquipoVisitanteNavigation)
                .FirstOrDefaultAsync(m => m.IdPartido == id);
            if (partido == null)
            {
                return NotFound();
            }

            return View(partido);
        }

        // POST: Partidoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var partido = await _context.Partidos.FindAsync(id);
            if (partido != null)
            {
                _context.Partidos.Remove(partido);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PartidoExists(int id)
        {
            return _context.Partidos.Any(e => e.IdPartido == id);
        }
    }
}
