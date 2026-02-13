using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AsistenciaV._1.Models;

namespace AsistenciaV._1.Controllers
{
    public class RegistroEntradasController : Controller
    {
        private readonly AsistenciaContext _context;

        public RegistroEntradasController(AsistenciaContext context)
        {
            _context = context;
        }

        // GET: RegistroEntradas
        public async Task<IActionResult> Index()
        {
            var asistenciaContext = _context.RegistroEntradas.Include(r => r.DniEmpleadoNavigation);
            return View(await asistenciaContext.ToListAsync());
        }

        // GET: RegistroEntradas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registroEntrada = await _context.RegistroEntradas
                .Include(r => r.DniEmpleadoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (registroEntrada == null)
            {
                return NotFound();
            }

            return View(registroEntrada);
        }

        // GET: RegistroEntradas/Create
        public IActionResult Create()
        {
            ViewData["DniEmpleado"] = new SelectList(_context.Empleados, "Dni", "Dni");
            return View();
        }

        // POST: RegistroEntradas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DniEmpleado,Fecha,HoraEntrada")] RegistroEntrada registroEntrada)
        {
            if (ModelState.IsValid)
            {
                _context.Add(registroEntrada);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DniEmpleado"] = new SelectList(_context.Empleados, "Dni", "Dni", registroEntrada.DniEmpleado);
            return View(registroEntrada);
        }

        // GET: RegistroEntradas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registroEntrada = await _context.RegistroEntradas.FindAsync(id);
            if (registroEntrada == null)
            {
                return NotFound();
            }
            ViewData["DniEmpleado"] = new SelectList(_context.Empleados, "Dni", "Dni", registroEntrada.DniEmpleado);
            return View(registroEntrada);
        }

        // POST: RegistroEntradas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DniEmpleado,Fecha,HoraEntrada")] RegistroEntrada registroEntrada)
        {
            if (id != registroEntrada.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(registroEntrada);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RegistroEntradaExists(registroEntrada.Id))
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
            ViewData["DniEmpleado"] = new SelectList(_context.Empleados, "Dni", "Dni", registroEntrada.DniEmpleado);
            return View(registroEntrada);
        }

        // GET: RegistroEntradas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registroEntrada = await _context.RegistroEntradas
                .Include(r => r.DniEmpleadoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (registroEntrada == null)
            {
                return NotFound();
            }

            return View(registroEntrada);
        }

        // POST: RegistroEntradas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var registroEntrada = await _context.RegistroEntradas.FindAsync(id);
            if (registroEntrada != null)
            {
                _context.RegistroEntradas.Remove(registroEntrada);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RegistroEntradaExists(int id)
        {
            return _context.RegistroEntradas.Any(e => e.Id == id);
        }
    }
}
