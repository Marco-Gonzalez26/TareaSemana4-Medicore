using Medicore.Data;
using Medicore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Medicore.Controllers
{
    [Authorize]
    public class PacientesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        public PacientesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        private async Task<Doctor?> GetCurrentDoctorAsync()
        {
            if (!User.IsInRole("Doctor"))
                return null;

            var userId = _userManager.GetUserId(User);
            return await _context.Doctores
                .FirstOrDefaultAsync(d => d.UserId == userId);
        }


        // GET: Pacientes
        public async Task<IActionResult> Index()
        {
            IQueryable<Paciente> query = _context.Pacientes.Include(p => p.Doctor);

            
            if (User.IsInRole("Doctor"))
            {
                var doctor = await GetCurrentDoctorAsync();
                if (doctor == null)
                    return NotFound("Doctor no encontrado");

                query = query.Where(p => p.DoctorId == doctor.DoctorId);
            }
            

            var pacientes = await query.ToListAsync();
            return View(pacientes);
        }

        // GET: Pacientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paciente = await _context.Pacientes
                .Include(p => p.Doctor)
                .FirstOrDefaultAsync(m => m.PacienteId == id);
            if (paciente == null)
            {
                return NotFound();
            }
            if (User.IsInRole("Doctor"))
            {
                var doctor = await GetCurrentDoctorAsync();
                if (doctor == null || paciente.DoctorId != doctor.DoctorId)
                    return Forbid();
            }

            return View(paciente);
        }

        // GET: Pacientes/Create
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

        // POST: Pacientes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PacienteId,DoctorId,Nombre,Apellido,Telefono,Email,FechaNacimiento")] Paciente paciente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(paciente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DoctorId"] = new SelectList(_context.Doctores, "DoctorId", "Apellido", paciente.DoctorId);
            return View(paciente);
        }

        // GET: Pacientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paciente = await _context.Pacientes.FindAsync(id);
            if (paciente == null)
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

            ViewData["DoctorId"] = new SelectList(doctores, "DoctorId", "NombreCompleto",paciente.DoctorId);

            return View(paciente);
        }

        // POST: Pacientes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PacienteId,DoctorId,Nombre,Apellido,Telefono,Email,FechaNacimiento")] Paciente paciente)
        {
            if (id != paciente.PacienteId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(paciente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PacienteExists(paciente.PacienteId))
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
            ViewData["DoctorId"] = new SelectList(_context.Doctores, "DoctorId", "Apellido", paciente.DoctorId);
            return View(paciente);
        }

        // GET: Pacientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paciente = await _context.Pacientes
                .Include(p => p.Doctor)
                .FirstOrDefaultAsync(m => m.PacienteId == id);
            if (paciente == null)
            {
                return NotFound();
            }

            return View(paciente);
        }

        // POST: Pacientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var paciente = await _context.Pacientes.FindAsync(id);
            if (paciente != null)
            {
                _context.Pacientes.Remove(paciente);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PacienteExists(int id)
        {
            return _context.Pacientes.Any(e => e.PacienteId == id);
        }
    }
}
