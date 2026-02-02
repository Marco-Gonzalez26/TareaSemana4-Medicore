using Medicore.Data;
using Medicore.Models.SistemaCitas.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Medicore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HorariosDoctoresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HorariosDoctoresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: HorariosDoctores
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.HorariosDisponibles.Include(h => h.Doctor);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: HorariosDoctores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var horarioDoctor = await _context.HorariosDisponibles
                .Include(h => h.Doctor)
                .FirstOrDefaultAsync(m => m.HorarioId == id);
            if (horarioDoctor == null)
            {
                return NotFound();
            }

            return View(horarioDoctor);
        }

        // GET: HorariosDoctores/Create
        public async Task<IActionResult> Create()
        {
            var doctores = await _context.Doctores
                .Select(d => new
                {
                    d.DoctorId,
                    NombreCompleto = "Dr. " + d.Nombre + " " + d.Apellido + " - " + d.Especialidad
                })
                .ToListAsync();

            ViewData["DoctorId"] = new SelectList(doctores, "DoctorId", "NombreCompleto");

            return View();
        }

        // POST: HorariosDoctores/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("HorarioId,DoctorId,DiaSemana,HoraInicio,HoraFin,Activo")] HorarioDoctor horarioDoctor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(horarioDoctor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DoctorId"] = new SelectList(_context.Doctores, "DoctorId", "Apellido", horarioDoctor.DoctorId);
            return View(horarioDoctor);
        }

        // GET: HorariosDoctores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var horario = await _context.HorariosDisponibles.FindAsync(id);
            if (horario == null)
            {
                return NotFound();
            }

            var doctores = await _context.Doctores
                .Select(d => new
                {
                    d.DoctorId,
                    NombreCompleto = "Dr. " + d.Nombre + " " + d.Apellido + " - " + d.Especialidad
                })
                .ToListAsync();

            ViewData["DoctorId"] = new SelectList(doctores, "DoctorId", "NombreCompleto", horario.DoctorId);

            return View(horario);
        }

        // POST: HorariosDoctores/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("HorarioId,DoctorId,DiaSemana,HoraInicio,HoraFin,Activo")] HorarioDoctor horarioDoctor)
        {
            if (id != horarioDoctor.HorarioId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(horarioDoctor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HorarioDoctorExists(horarioDoctor.HorarioId))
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
            ViewData["DoctorId"] = new SelectList(_context.Doctores, "DoctorId", "Apellido", horarioDoctor.DoctorId);
            return View(horarioDoctor);
        }

        // GET: HorariosDoctores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var horarioDoctor = await _context.HorariosDisponibles
                .Include(h => h.Doctor)
                .FirstOrDefaultAsync(m => m.HorarioId == id);
            if (horarioDoctor == null)
            {
                return NotFound();
            }

            return View(horarioDoctor);
        }

        // POST: HorariosDoctores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var horarioDoctor = await _context.HorariosDisponibles.FindAsync(id);
            if (horarioDoctor != null)
            {
                _context.HorariosDisponibles.Remove(horarioDoctor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HorarioDoctorExists(int id)
        {
            return _context.HorariosDisponibles.Any(e => e.HorarioId == id);
        }
    }
}
