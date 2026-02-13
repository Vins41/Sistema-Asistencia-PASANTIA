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
    public class RegistroSalidasController : Controller
    {
        private readonly AsistenciaContext _context;

        public RegistroSalidasController(AsistenciaContext context)
        {
            _context = context;
        }

        // GET: RegistroSalidas
        public async Task<IActionResult> Index()
        {
            var asistenciaContext = _context.RegistroSalidas.Include(r => r.DniEmpleadoNavigation);
            return View(await asistenciaContext.ToListAsync());
        }

        // GET: RegistroSalidas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registroSalida = await _context.RegistroSalidas
                .Include(r => r.DniEmpleadoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (registroSalida == null)
            {
                return NotFound();
            }

            return View(registroSalida);
        }

        // GET: RegistroSalidas/Create
        public IActionResult Create()
        {
            ViewData["DniEmpleado"] = new SelectList(_context.Empleados, "Dni", "Dni");
            return View();
        }

        // POST: RegistroSalidas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DniEmpleado,Fecha,HoraSalida")] RegistroSalida registroSalida)
        {
            if (ModelState.IsValid)
            {
                _context.Add(registroSalida);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DniEmpleado"] = new SelectList(_context.Empleados, "Dni", "Dni", registroSalida.DniEmpleado);
            return View(registroSalida);
        }

        // GET: RegistroSalidas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registroSalida = await _context.RegistroSalidas.FindAsync(id);
            if (registroSalida == null)
            {
                return NotFound();
            }
            ViewData["DniEmpleado"] = new SelectList(_context.Empleados, "Dni", "Dni", registroSalida.DniEmpleado);
            return View(registroSalida);
        }

        // POST: RegistroSalidas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DniEmpleado,Fecha,HoraSalida")] RegistroSalida registroSalida)
        {
            if (id != registroSalida.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(registroSalida);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RegistroSalidaExists(registroSalida.Id))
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
            ViewData["DniEmpleado"] = new SelectList(_context.Empleados, "Dni", "Dni", registroSalida.DniEmpleado);
            return View(registroSalida);
        }

        // GET: RegistroSalidas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registroSalida = await _context.RegistroSalidas
                .Include(r => r.DniEmpleadoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (registroSalida == null)
            {
                return NotFound();
            }

            return View(registroSalida);
        }

        // POST: RegistroSalidas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var registroSalida = await _context.RegistroSalidas.FindAsync(id);
            if (registroSalida != null)
            {
                _context.RegistroSalidas.Remove(registroSalida);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RegistroSalidaExists(int id)
        {
            return _context.RegistroSalidas.Any(e => e.Id == id);
        }
    }
}
