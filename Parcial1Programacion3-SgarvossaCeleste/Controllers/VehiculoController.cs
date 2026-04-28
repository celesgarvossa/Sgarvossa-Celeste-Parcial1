using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Parcial1Programacion3_SgarvossaCeleste.Datos;
using Parcial1Programacion3_SgarvossaCeleste.Models;

namespace Parcial1Programacion3_SgarvossaCeleste.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly AppDbContext _context;

        public VehiculoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Vehiculo
        public async Task<IActionResult> Index()
        {
            var vehiculos = await _context.Vehiculos
                .Include(p => p.TipoVehiculo)
                .OrderBy(p => p.nombreDuenio)
                .ToListAsync();

            if (vehiculos == null || !vehiculos.Any())
            {
            ViewBag.MensajeVacio = "Aún no se ha cargado ningún vehículo.";
            }
            
            return View(vehiculos);
        }

        // GET: Vehiculo/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehiculo = await _context.Vehiculos
                .Include(v => v.TipoVehiculo)
                .FirstOrDefaultAsync(m => m.patente == id);
            if (vehiculo == null)
            {
                return NotFound();
            }

            return View(vehiculo);
        }

        // GET: Vehiculo/Create
        public IActionResult Create()
        {
            ViewData["tipoVehiculoId"] = new SelectList(_context.TipoVehiculos, "Id", "Descripcion");
            return View();
        }

        // POST: Vehiculo/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("patente,anio,nombreDuenio,tipoVehiculoId")] Vehiculo vehiculo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vehiculo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["tipoVehiculoId"] = new SelectList(_context.TipoVehiculos, "Id", "Descripcion", vehiculo.tipoVehiculoId);
            return View(vehiculo);
        }

        // GET: Vehiculo/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo == null)
            {
                return NotFound();
            }
            ViewData["tipoVehiculoId"] = new SelectList(_context.TipoVehiculos, "Id", "Descripcion", vehiculo.tipoVehiculoId);
            return View(vehiculo);
        }

        // POST: Vehiculo/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("patente,anio,nombreDuenio,tipoVehiculoId")] Vehiculo vehiculo)
        {
            if (id != vehiculo.patente)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vehiculo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VehiculoExists(vehiculo.patente))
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
            ViewData["tipoVehiculoId"] = new SelectList(_context.TipoVehiculos, "Id", "Descripcion", vehiculo.tipoVehiculoId);
            return View(vehiculo);
        }

        // GET: Vehiculo/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehiculo = await _context.Vehiculos
                .Include(v => v.TipoVehiculo)
                .FirstOrDefaultAsync(m => m.patente == id);
            if (vehiculo == null)
            {
                return NotFound();
            }

            return View(vehiculo);
        }

        // POST: Vehiculo/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo != null)
            {
                _context.Vehiculos.Remove(vehiculo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VehiculoExists(string id)
        {
            return _context.Vehiculos.Any(e => e.patente == id);
        }


        public async Task<IActionResult> PorVehiculo()
        {
            var cantidadVehiculosPorTipo = await
                _context.Vehiculos
                .Include(v => v.TipoVehiculo)
                .GroupBy(v => v.TipoVehiculo.Descripcion)
                .Select(g => new { TipoVehiculo = g.Key, Cantidad = g.Count() })
                .ToListAsync();
            ViewBag.Lista = cantidadVehiculosPorTipo;
            return View();

        }
    }
}
