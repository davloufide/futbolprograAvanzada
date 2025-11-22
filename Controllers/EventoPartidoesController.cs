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
    public class EventoPartidoesController : Controller
    {
        private readonly FutbolDbContext _context;

        public EventoPartidoesController(FutbolDbContext context)
        {
            _context = context;
        }

        // GET: EventoPartidoes
        public async Task<IActionResult> Index()
        {
            var futbolDbContext = _context.EventoPartidos.Include(e => e.IdJugadorNavigation).Include(e => e.IdPartidoNavigation);
            return View(await futbolDbContext.ToListAsync());
        }

        // GET: EventoPartidoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventoPartido = await _context.EventoPartidos
                .Include(e => e.IdJugadorNavigation)
                .Include(e => e.IdPartidoNavigation)
                .FirstOrDefaultAsync(m => m.IdEventoPartido == id);
            if (eventoPartido == null)
            {
                return NotFound();
            }

            return View(eventoPartido);
        }

        // GET: EventoPartidoes/Create
        public IActionResult Create()
        {
            ViewData["IdJugador"] = new SelectList(_context.Jugadors, "IdJugador", "IdJugador");
            ViewData["IdPartido"] = new SelectList(_context.Partidos, "IdPartido", "IdPartido");
            return View();
        }

        // POST: EventoPartidoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdEventoPartido,IdPartido,IdJugador,Minuto,TipoEvento")] EventoPartido eventoPartido)
        {
            //if (ModelState.IsValid)
            //{
            //    _context.Add(eventoPartido);
            //    await _context.SaveChangesAsync();
            //    return RedirectToAction(nameof(Index));
            //}

            _context.Add(eventoPartido);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
            ViewData["IdJugador"] = new SelectList(_context.Jugadors, "IdJugador", "IdJugador", eventoPartido.IdJugador);
            ViewData["IdPartido"] = new SelectList(_context.Partidos, "IdPartido", "IdPartido", eventoPartido.IdPartido);
            return View(eventoPartido);
        }

        // GET: EventoPartidoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventoPartido = await _context.EventoPartidos.FindAsync(id);
            if (eventoPartido == null)
            {
                return NotFound();
            }
            ViewData["IdJugador"] = new SelectList(_context.Jugadors, "IdJugador", "IdJugador", eventoPartido.IdJugador);
            ViewData["IdPartido"] = new SelectList(_context.Partidos, "IdPartido", "IdPartido", eventoPartido.IdPartido);
            return View(eventoPartido);
        }

        // POST: EventoPartidoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdEventoPartido,IdPartido,IdJugador,Minuto,TipoEvento")] EventoPartido eventoPartido)
        {
            if (id != eventoPartido.IdEventoPartido)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(eventoPartido);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventoPartidoExists(eventoPartido.IdEventoPartido))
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
            ViewData["IdJugador"] = new SelectList(_context.Jugadors, "IdJugador", "IdJugador", eventoPartido.IdJugador);
            ViewData["IdPartido"] = new SelectList(_context.Partidos, "IdPartido", "IdPartido", eventoPartido.IdPartido);
            return View(eventoPartido);
        }

        // GET: EventoPartidoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventoPartido = await _context.EventoPartidos
                .Include(e => e.IdJugadorNavigation)
                .Include(e => e.IdPartidoNavigation)
                .FirstOrDefaultAsync(m => m.IdEventoPartido == id);
            if (eventoPartido == null)
            {
                return NotFound();
            }

            return View(eventoPartido);
        }

        // POST: EventoPartidoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventoPartido = await _context.EventoPartidos.FindAsync(id);
            if (eventoPartido != null)
            {
                _context.EventoPartidos.Remove(eventoPartido);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EventoPartidoExists(int id)
        {
            return _context.EventoPartidos.Any(e => e.IdEventoPartido == id);
        }
    }
}
